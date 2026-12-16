using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public interface ISceneOverlay
{
    Task Show();
    Task Hide();
}