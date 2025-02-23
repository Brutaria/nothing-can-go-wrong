using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
[System.Serializable]
public class Position
{
    public int i;
    public int j;
    public override int GetHashCode()
    {
        return HashCode.Combine(i, j);
    }

    public override string ToString()
    {
        return string.Format("[Position: i={0}, j={1}]", i, j);
    }

    public override bool Equals(object obj)
    {
        if (obj is Position)
        {
            return ((Position) obj).i == i && ((Position) obj).j == j;
        }
        return false;
    }

    public int DistanceTo(Position other)
    {
        return Math.Abs(other.i - i) + Math.Abs(other.j - j);
    }
    public Position Move(int ii, int jj)
    {
        return new Position(i+ii, j+jj);
    }
    public Position(int i, int j)
    {
        this.i = i;
        this.j = j;
    }

    public Vector2 ToVector2(Vector2 origin, float distance)
    {
        return new Vector2(origin.x + j*distance, origin.y + i*distance);
    }
}
public class Edge
{
    public Position start;
    public float cost;
}

public class EnemyMovement : MonoBehaviour
{
    // Start is called before the first frame update
    private Rigidbody2D playerRb;
    private Rigidbody2D rb;
    public float speed;
    public LayerMask obstacleLayer;
    public float rangeFromPlayer;
    public float range;
    public float distance=1;
    public float refreshRate;
    public float dieRange;
    private List<Position> path=new List<Position>();
    private Vector2 pathOrigin;
    private float lastRefresh;
    
    void Start()
    {
        lastRefresh = Time.time;
        playerRb = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        distance = Mathf.Max(0.1f, distance); // Stop crashing
        if((rb.position-playerRb.position).magnitude > dieRange)Destroy(gameObject);
        if (rb.position.x-playerRb.position.x > 0)
        {
            rb.transform.localScale = new Vector3(1, 1, 1);
        }
        else if (rb.velocity.x-playerRb.position.x < 0)
        {
            rb.transform.localScale = new Vector3(-1, 1, 1);
        }
        var target = (rb.position - playerRb.position).normalized * rangeFromPlayer + playerRb.position;
        if ((rb.position - target).magnitude < distance)
        {
            return;
        }
        if (Time.time - lastRefresh > refreshRate || path.Count == 0)
        {
            lastRefresh = Time.time;
            pathOrigin = new Vector2(transform.position.x, transform.position.y);
            
            var grid = InitGrid(pathOrigin, playerRb.position);
            var playerPos = CheckForPlayer(grid, pathOrigin, target);
            
            path = PathFinder(grid, playerPos);
        }
        else
        {
            var currentPosition = rb.position;
            var next = path.First();
            var nextPos = next.ToVector2(pathOrigin,distance);
            if ((nextPos-currentPosition).magnitude <= distance)
            {
                path.Remove(next);
            }

            //Debug.DrawLine(currentPosition,nextPos,Color.red);
            
            var motion=(nextPos - currentPosition).normalized*speed;
            rb.velocity = motion * Time.fixedDeltaTime;
        }


    }
    
    private Dictionary<Position,List<Position>> InitGrid(Vector2 start_point, Vector2 end_point)
    {

       List<Vector2> directions = new List<Vector2>();
       directions.Add(Vector2.up);
       directions.Add(Vector2.down);
       directions.Add(Vector2.left);
       directions.Add(Vector2.right);
       
        //init grid
        Dictionary<Position, List<Position>> edges = new Dictionary<Position, List<Position>>();
        Queue<Position> queue = new Queue<Position>();
        queue.Enqueue(new Position(0,0));
        edges[new Position(0,0)] = new List<Position>();
        
        while (queue.Count > 0)
        {
            Position position = queue.Dequeue();
            foreach (var dir in directions)
            {
                int ii = Mathf.RoundToInt(dir.y);
                int jj = Mathf.RoundToInt(dir.x);
                var newPos = position.Move(ii, jj);
                if (!Physics2D.Linecast(position.ToVector2(start_point, distance),newPos.ToVector2(start_point,distance),obstacleLayer) && (newPos.ToVector2(start_point, distance)-start_point).magnitude < range)
                {
                    edges[position].Add(newPos);
                    if (!edges.ContainsKey(newPos))
                    {
                        queue.Enqueue(newPos);
                        edges.Add(newPos, new List<Position>());
                    }
                }
            }
        }
        
        return edges;
    }
    
    #nullable enable 
    private Position CheckForPlayer(Dictionary<Position,List<Position>> grid,Vector2 start_point,Vector2 player_point)
    {
       
        Position? closest = new Position(0,0);
        float closest_distance = float.PositiveInfinity;
        foreach (var pos in grid.Keys)
        {
            float currentDistance = (pos.ToVector2(start_point, distance) - player_point).magnitude;
            if (currentDistance < closest_distance)
            {
                closest = pos;
                closest_distance = currentDistance;
            }
        }

        return closest;
    }

    private List<Position> PathFinder(Dictionary<Position, List<Position>> grid, Position player_point)
    {
        Position origin = new Position(0, 0);
        var distanceComparer=Comparer<Position>.Create(((p1, p2) =>
        {
            int d1 = p1.DistanceTo(origin);
            int d2 = p2.DistanceTo(origin);

            if (d1 != d2)
                return d1 - d2; // Sort by distance

            // Ensure stable ordering for equal distances
            if (p1.i != p2.i)
                return p1.i - p2.i;

            return p1.j - p2.j;
        }));
        
        SortedSet<Position> open = new SortedSet<Position>(distanceComparer);
        Dictionary<Position,Edge> closed = new Dictionary<Position,Edge>();
        open.Add(player_point);
        closed.Add(player_point, new Edge{cost = 0});
        
        while (open.Count > 0)
        {
            var node = open.First();
            open.Remove(node);
            foreach (var neigh in grid[node])
            {
                if (neigh.Equals(origin))
                {
                    List<Position> path = new List<Position>();
                    path.Add(node);
                    while (!path.Last().Equals(player_point) && !closed[path.Last()].start.Equals(player_point))
                    {
                        path.Add(closed[path.Last()].start);
                    }
                    return path;
                }

                if (!closed.ContainsKey(neigh) || closed[neigh].cost > closed[node].cost + 1)
                {
                    if(closed.ContainsKey(neigh))closed[neigh]=new Edge{cost=closed[node].cost+1,start = node};
                    else closed.Add(neigh,new Edge{cost=closed[node].cost+1,start = node});
                    open.Add(neigh);
                }
                
            }
        }

        return new List<Position>();
    }
}

