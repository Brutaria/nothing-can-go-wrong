using UnityEngine;
namespace NothingCanGoWrong.Extensions
{
    public static class VectorExtension
    {
        public static Vector2 ToVector2(this Vector3 v) => new Vector2(v.x, v.y);
    }
}