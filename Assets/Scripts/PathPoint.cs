using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathPoints : MonoBehaviour
{
    public Color lineColor = Color.white;

    private void OnDrawGizmos()
    {
        Gizmos.color = lineColor;

        for (int i = 0; i < transform.childCount; i++)
        {
            int j = GetNextIndex(i);
            Gizmos.DrawSphere(GetWaypoint(i), 1f);
            Gizmos.DrawLine(GetWaypoint(i), GetWaypoint(j));

        }
    }
    public int GetNextIndex(int i)
    {
        if (i + 1 == transform.childCount)
        {
            return 0;
        }
        return i + 1;
    }
    public Vector3 GetWaypoint(int i)
    {
        return transform.GetChild(i).position;
    }

    public int NodeCount()
    {
        return transform.childCount;
    }
}
