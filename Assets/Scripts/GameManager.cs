using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public PlayerController player;
    EnemyController[] enemies;
    public UIHandler uiHandler;

    // «Спробувати більше»: прапорець, щоб кінець гри спрацьовував один раз
    bool gameOver;

    void Start()
    {
        enemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Update()
    {
        if (gameOver)
        {
            return;
        }

        uiHandler.SetCounter(FixedCount(), enemies.Length);

        if (player.health <= 0)
        {
            gameOver = true;
            uiHandler.DisplayLoseScreen();
            Invoke(nameof(ReloadScene), 3f);
        }
        else if (AllEnemiesFixed())
        {
            gameOver = true;
            uiHandler.DisplayWinScreen();
            Invoke(nameof(ReloadScene), 3f);
        }
    }

    bool AllEnemiesFixed()
    {
        foreach (EnemyController enemy in enemies)
        {
            if (enemy.isBroken) return false;
        }
        return true;
    }

    int FixedCount()
    {
        int count = 0;
        foreach (EnemyController enemy in enemies)
        {
            if (!enemy.isBroken) count++;
        }
        return count;
    }
}
