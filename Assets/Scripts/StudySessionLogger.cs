using System;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Writes anonymous, local study interaction events to CSV in Application.persistentDataPath.
/// Do not enter participant names, emails, student IDs, or other identifying information.
/// </summary>
public sealed class StudySessionLogger : MonoBehaviour
{
    private string filePath;
    private string sessionId;
    private string condition;
    private float startedAt;
    private bool isActive;

    public string CurrentFilePath { get { return filePath; } }

    public void BeginSession(string conditionName)
    {
        if (isActive) EndSession("restarted");
        condition = string.IsNullOrEmpty(conditionName) ? "unspecified" : conditionName;
        sessionId = Guid.NewGuid().ToString("N").Substring(0, 10);
        startedAt = Time.realtimeSinceStartup;
        string folder = Path.Combine(Application.persistentDataPath, "StudyLogs");
        Directory.CreateDirectory(folder);
        filePath = Path.Combine(folder, "study-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + sessionId + ".csv");
        File.WriteAllText(filePath, "session_id,condition,event,elapsed_seconds,node_id,choice\n", Encoding.UTF8);
        isActive = true;
        LogEvent("session_started", "", "");
        Debug.Log("Study log created: " + filePath);
    }

    public void LogEvent(string eventName, string nodeId, string choice)
    {
        if (!isActive || string.IsNullOrEmpty(filePath)) return;
        string row = Csv(sessionId) + "," + Csv(condition) + "," + Csv(eventName) + "," +
            (Time.realtimeSinceStartup - startedAt).ToString("F3", System.Globalization.CultureInfo.InvariantCulture) + "," +
            Csv(nodeId) + "," + Csv(choice) + Environment.NewLine;
        File.AppendAllText(filePath, row, Encoding.UTF8);
    }

    public void EndSession(string reason)
    {
        if (!isActive) return;
        LogEvent("session_ended:" + reason, "", "");
        isActive = false;
    }

    private static string Csv(string value)
    {
        value = value ?? "";
        return "\"" + value.Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ") + "\"";
    }

    private void OnApplicationQuit() { EndSession("application_quit"); }
}
