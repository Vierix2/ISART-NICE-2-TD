using UnityEngine;
using System.Runtime.CompilerServices;
public class DB
{
    public static void Log(object message,[CallerMemberName] string member = "",[CallerFilePath] string file = "")
    {
        string className = System.IO.Path.GetFileNameWithoutExtension(file);
        Debug.Log($"[{className}.{member}] "+message);
    }
    public static void LogWarning(object message,[CallerMemberName] string member = "",[CallerFilePath] string file = "")
    {
        string className = System.IO.Path.GetFileNameWithoutExtension(file);
        Debug.LogWarning($"[{className}.{member}] "+message);
    }
    public static void LogError(object message,[CallerMemberName] string member = "",[CallerFilePath] string file = "")
    {
        string className = System.IO.Path.GetFileNameWithoutExtension(file);
        Debug.LogError($"[{className}.{member}] "+message);
    }
}
