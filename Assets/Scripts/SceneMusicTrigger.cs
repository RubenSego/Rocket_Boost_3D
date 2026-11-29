using UnityEngine;

public class SceneMusicTrigger : MonoBehaviour
{
    [SerializeField] private AudioClip sceneMusic;
    [SerializeField] private bool loop = true;

    private bool musicStarted;

    private void Awake()
    {
        TryPlayMusic();
    }

    private void Start()
    {
        if (!musicStarted)
        {
            TryPlayMusic();
        }
    }

    private void TryPlayMusic()
    {
        if (musicStarted || sceneMusic == null || AudioManager.Instance == null)
            return;

        AudioManager.Instance.PlayMusic(sceneMusic, loop);
        musicStarted = true;
    }
}