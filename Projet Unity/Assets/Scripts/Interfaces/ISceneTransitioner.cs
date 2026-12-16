using System.Threading.Tasks;
using UnityEngine;

public interface ISceneTransitioner
{
    bool IsTransitioning { get; }
    Task TransitionToAsync(string ScenenName);
}
