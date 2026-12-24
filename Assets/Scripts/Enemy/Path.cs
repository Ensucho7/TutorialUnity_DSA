using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
    public List<Transform> waypoints = new List<Transform>();
    public bool drawAsLoop = true;
    public bool drawNumbers = true;
    public bool alwaysDrawPath;
    public Color pathColor = Color.green;

    void OnDrawGizmos()
    {
        if (alwaysDrawPath)
            DrawPath();
    }

    void OnDrawGizmosSelected()
    {
        if (!alwaysDrawPath)
            DrawPath();
    }

    void DrawPath()
    {
        Gizmos.color = pathColor;
        for (int i = 0; i < waypoints.Count; i++)
        {
            Transform point = waypoints[i];
            if (point == null)
                continue;
            int next = (i + 1) % waypoints.Count;
            if ((next != 0 || drawAsLoop) && waypoints[next] != null)
                Gizmos.DrawLine(point.position, waypoints[next].position);
#if UNITY_EDITOR
            if (drawNumbers)
            {
                GUIStyle style = new GUIStyle(UnityEditor.EditorStyles.boldLabel);
                style.normal.textColor = pathColor;
                UnityEditor.Handles.Label(point.position, (i + 1).ToString(), style);
            }
#endif
        }
    }
}
