using UnityEngine;
using System.Runtime.CompilerServices;
public class DB
{
    public static void Log(object message,[CallerMemberName] string member = "",[CallerFilePath] string file = "")
    {
        string className = System.IO.Path.GetFileNameWithoutExtension(file);
        Debug.Log($"[{className}.{member}] "+message);
    }
}
