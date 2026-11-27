using System;
using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject pauseTitle;
    private GameObject pauseObjInstance;
    public bool isPaused;
    public static Action OnGameUnpaused;
    void Awake()
    {
        isPaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ResetStatics()
    {
        OnGameUnpaused = null;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) | Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
            {
                UnpauseGame();
            }
            else
            {
                PauseGame();
            }
            
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
        pauseObjInstance = Instantiate(pauseTitle, pauseMenu.transform);
    }

    public void UnpauseGame()
    {
        OnGameUnpaused?.Invoke();
        isPaused = false;
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
    }
}
