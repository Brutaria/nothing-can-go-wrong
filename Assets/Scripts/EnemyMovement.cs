using System;
using System.Collections;
using System.Collections.Generic;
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
    public Vector2 end;
    public float cost;
}

public class EnemyMovement : MonoBehaviour
{
    // Start is called before the first frame update
    private CharacterController player_controller;
    private CharacterController controller;
    public float speed;
    public LayerMask obstacleLayer;
    
    public float range;
    public float distance=1;
    
    
    void Start()
    {
        player_controller = GameObject.FindGameObjectWithTag("Player").GetComponent<CharacterController>();
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        distance = Mathf.Max(0.1f, distance);// Stop crashing
        var grid = InitGrid(transform.position, player_controller.transform.position);
        var playerPos = CheckForPlayer(grid, transform.position, player_controller.transform.position);
        
        Vector2 nextPosition=PathFinder(grid, playerPos).ToVector2(transform.position, distance);
        controller.Move(new Vector2(nextPosition.x-transform.position.x, nextPosition.y-transform.position.y).normalized * speed * Time.deltaTime);
        
        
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
                if (!Physics.Linecast(position.ToVector2(start_point, distance), newPos.ToVector2(start_point,distance),obstacleLayer) && (newPos.ToVector2(start_point, distance)-start_point).magnitude < range)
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
        
        foreach (var edge in edges)
        {
            foreach (var end in edge.Value)
            {
               //Debug.DrawLine(edge.Key.ToVector2(start_point,distance),end.ToVector2(start_point,distance),Color.red);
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

    private Position PathFinder(Dictionary<Position, List<Position>> grid, Position player_point)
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
        Dictionary<Position,int> closed = new Dictionary<Position,int>();
        open.Add(player_point);
        closed.Add(player_point, 0);
        
        while (open.Count > 0)
        {
            var node = open.First();
            open.Remove(node);
            foreach (var neigh in grid[node])
            {
                if (neigh.Equals(origin))
                {
                    return node;
                }

                if (!closed.ContainsKey(neigh) || closed[neigh] > closed[node] + 1)
                {
                    if(closed.ContainsKey(neigh))closed[neigh]=closed[node] + 1;
                    else closed.Add(neigh,closed[node]+1);
                    open.Add(neigh);
                }
                
            }
        }

        return player_point;
    }
}

