using UnityEngine;
using UnityEngine.SceneManagement;

public class ProgressManager : MonoBehaviour
{
    public static ProgressManager Instance { get; private set; }

    private const string UnlockedLevelKey = "MaxUnlockedLevel";
    private const string AllCompletedKey = "AllLevelsCompleted";

    [Header("Scenes Config")]
    [SerializeField] private string[] levelSceneNames = { "Level1", "Level2", "Level3" };

    public int TotalLevels => levelSceneNames.Length;

    public int MaxUnlockedLevel
    {
        get => PlayerPrefs.GetInt(UnlockedLevelKey, 1);
        private set
        {
            int clamped = Mathf.Clamp(value, 1, TotalLevels);
            PlayerPrefs.SetInt(UnlockedLevelKey, clamped);
            PlayerPrefs.Save();
        }
    }

    public bool AllLevelsCompleted
    {
        get => PlayerPrefs.GetInt(AllCompletedKey, 0) == 1;
        private set
        {
            PlayerPrefs.SetInt(AllCompletedKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool IsLevelUnlocked(int levelNumber)
    {
        if (AllLevelsCompleted) return true;
        return levelNumber <= MaxUnlockedLevel;
    }

    public void CompleteLevel(int completedLevelNumber)
    {
        if (completedLevelNumber >= TotalLevels)
        {
            AllLevelsCompleted = true;
            MaxUnlockedLevel = TotalLevels;
        }
        else if (completedLevelNumber + 1 > MaxUnlockedLevel)
        {
            MaxUnlockedLevel = completedLevelNumber + 1;
        }
    }

    public void PlayLatestUnlockedLevel()
    {
        int targetLevel = Mathf.Clamp(MaxUnlockedLevel, 1, TotalLevels);
        LoadLevel(targetLevel);
    }

    public void LoadLevel(int levelNumber)
    {
        int index = levelNumber - 1;
        if (index < 0 || index >= levelSceneNames.Length) return;

        SceneManager.LoadScene(levelSceneNames[index]);
    }

    [ContextMenu("Reset Progress")]
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedLevelKey);
        PlayerPrefs.DeleteKey(AllCompletedKey);
        PlayerPrefs.Save();
    }
}