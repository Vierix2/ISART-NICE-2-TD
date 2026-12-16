using UnityEngine;

public interface IRunProgressWriter
{
    void AdvanceLevel(int MaxLevel = 5);
    void Setlevel(int Level, int MaxLevel = 5);
    void ResetRun(int StartingLevel = 1);

}
