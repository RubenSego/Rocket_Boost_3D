using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelMenuUI : MonoBehaviour
{
    [Serializable]
    public class LevelSlotUI
    {
        public int levelNumber = 1;
        public string realTitle;
        public string lockedTitle = "???";
        public TMP_Text titleText;
        public Button playButton;
        public Image buttonImage;
        public TMP_Text buttonLabel;

        [Header("Unlocked Sprites (Play)")]
        public Sprite unlockedSprite;
        public Sprite unlockedPressedSprite;

        [Header("Locked Sprites")]
        public Sprite lockedSprite;
        public Sprite lockedPressedSprite;
    }

    [SerializeField] private LevelSlotUI[] levelSlots;
    [SerializeField] private Button mainPlayButton;

    private void OnEnable()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (mainPlayButton != null && ProgressManager.Instance != null)
        {
            mainPlayButton.onClick.RemoveAllListeners();
            mainPlayButton.onClick.AddListener(() => ProgressManager.Instance.PlayLatestUnlockedLevel());
        }

        foreach (LevelSlotUI slot in levelSlots)
        {
            bool unlocked = ProgressManager.Instance != null && ProgressManager.Instance.IsLevelUnlocked(slot.levelNumber);

            if (slot.titleText != null)
            {
                slot.titleText.text = unlocked
                    ? $"Level {slot.levelNumber} - {slot.realTitle}"
                    : $"Level {slot.levelNumber} - {slot.lockedTitle}";
            }

            if (slot.playButton != null)
            {
                slot.playButton.interactable = true;
                slot.playButton.onClick.RemoveAllListeners();

                int targetLevel = slot.levelNumber;
                if (unlocked && ProgressManager.Instance != null)
                {
                    slot.playButton.onClick.AddListener(() => ProgressManager.Instance.LoadLevel(targetLevel));
                }

                Sprite targetPressed = unlocked ? slot.unlockedPressedSprite : slot.lockedPressedSprite;
                if (targetPressed != null)
                {
                    SpriteState state = slot.playButton.spriteState;
                    state.pressedSprite = targetPressed;
                    slot.playButton.spriteState = state;
                }
            }

            Image targetImage = slot.buttonImage != null
                ? slot.buttonImage
                : (slot.playButton != null ? slot.playButton.image : null);

            Sprite targetSprite = unlocked ? slot.unlockedSprite : slot.lockedSprite;
            if (targetImage != null && targetSprite != null)
            {
                targetImage.sprite = targetSprite;
            }

            if (slot.buttonLabel != null)
            {
                slot.buttonLabel.text = unlocked ? "Play" : "Locked";
            }
        }
    }
}