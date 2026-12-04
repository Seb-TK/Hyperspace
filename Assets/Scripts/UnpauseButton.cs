using UnityEngine;

public class UnpauseButton : MonoBehaviour
{
    PauseManager pauseManager;
    void Start()
    {
        pauseManager = FindAnyObjectByType<PauseManager>();
    }
    public void OnUnpausePress()
    {
        pauseManager.UnpauseGame();
    }
}
