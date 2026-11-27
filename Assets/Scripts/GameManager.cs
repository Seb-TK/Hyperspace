using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    public GameObject worldPlane;

    void Awake()
    {
        GameObject player = GameObject.Instantiate(playerPrefab);
        ResetStatics();
    }

    private void ResetStatics()
    {
        EnemyManager enemyManager = FindAnyObjectByType<EnemyManager>();
        UpgradeManager upgradeManager = FindAnyObjectByType<UpgradeManager>();
        PlayerStats playerStats = FindAnyObjectByType<PlayerStats>();
        PauseManager pauseManager = FindAnyObjectByType<PauseManager>();

        Card.ResetStatics();
        enemyManager.ResetStatics();
        upgradeManager.ResetStatics();
        playerStats.ResetStatics();
        pauseManager.ResetStatics();
    }

    public void OnPlayerDeath()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnExitToMenu()
    {
        ResetStatics();
        SceneManager.LoadScene("MainMenu");
    }

}
