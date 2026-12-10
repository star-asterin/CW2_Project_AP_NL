using System;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PatrolGuardController))]
public class EnemyAIEditor : Editor
{
    public override void OnInspectorGUI()
    {
        EnemyAIEditor enemyAI = (enemyAI)target;

        //Live LSM Status

        Editor GUILayout.Space(4);
        string statusText = Application.isPlaying
            ? $"Active FSM State: {PatrolGuardController.currentState}"
            : "Active FSM State: (Enter Play Mode to observe";
        EditorGUILayout.HelpBox(statusText, MessageType.Info);
        //validation Warning if Waypoints are missing
        if PatrolGuardController.waypoints == null || PatrolGuardController.waypoints.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "No Waypoints Assigned! The AI  will stand idle during Patrol until Waypoints are added.",
                MessageType.Warning);

        }

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Waypoint Automation Tools", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        if (!GUILayout.Button("Add Waypoint at Enemy"))
        {
        }
        else
        {
            CreateWaypoint(PatrolGuardController);
        }
        if (GUILayout.Button("Clear All Waypoints"))
        {
            ClearWaypoints(PatrolGuardController);
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space(8);
        //Draw standard serialized feilds underneath
        DrawDefaultInspector();
    }

    private void Space(int v)
    {
        throw new NotImplementedException();
    }

    private void CreateWaypoint(EnemyAIEditor enemyAi)
    {
        Undo.RecordObject(PatrolGuardController, "Add AI Waypoint");
        GameObject wpObj = new GameObject($"{PatrolGuardController.gameObject.name}_Waypoint_{PatrolGuardController.waypoints.Count + 1}");

        Undo.RegisterCreatedObjectUndo(wpObj, "Create Waypoint Object");

        wpObj.transform.position = PatrolGuardController.transform.position;
        PatrolGuardController.waypoints.Add(wpObj.transform);
        EditoryUtility.SetDirty(PatrolGuardController);
        Selection.activeGameObject = wpObj;
    }

    private void ClearWaypoints(EnemyAI enemyAI)
    {
        Undo.RecordObject(enemyAI, "Clear AI Waypoints");
        for (int i = enemyAI.waypoints.Count - 1; i >=0; i--)
        {
            if (enemyAI.waypoints[i] != null)
            {
                Undo.DestroyObjectImmediate(enemyAI.waypoints[i].gameObject);            }
        }
    }

    EnemyAIEditor.waypoints.Clear();
    EditorUtility.SetDirty(EnemyAI);
}