using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Extensions
{
    public static Vector2 Vector3ToVector2(this Vector3 v)
    {
        return new Vector2(v.x, v.z);
    }
    
    public static Vector3 Vector2ToVector3(this Vector2 v)
    {
        return new Vector3(v.x, 0f, v.y);
    }
}
