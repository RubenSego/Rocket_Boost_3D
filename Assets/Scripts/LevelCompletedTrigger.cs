using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteTrigger : MonoBehaviour
{
    [SerializeField] private int currentLevelNumber = 1;
    [SerializeField] private string nextSceneName = "Level2";
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private GameObject levelCompletedPanel;
    [SerializeField] private bool pauseGameWhenCompleted = true;

    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered || !other.CompareTag(playerTag)) return;
        triggered = true;

        if (ProgressManager.Instance != null)
        {
            ProgressManager.Instance.CompleteLevel(currentLevelNumber);
        }

        if (levelCompletedPanel != null)
        {
            levelCompletedPanel.SetActive(true);
        }

        if (pauseGameWhenCompleted)
        {
            Time.timeScale = 0f;
        }
    }

    public void GoToNextLevel()
    {
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}