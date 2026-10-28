using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenuManager : MonoBehaviour
{
    [Header("Buttons")]
    public Button startButton;
    public Button levelSelectButton;
    public Button settingsButton;
    public Button quitButton;

    [Header("Settings Panel")]
    public GameObject settingsPanel;
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Button settingsBackButton;
    public Image settingsBackground;

    [Header("Title")]
    public Text titleText;

    [Header("UI Elements")]
    public Text masterVolumeLabel;
    public Text musicVolumeLabel;
    public Text sfxVolumeLabel;
    public Image panelBackground;
    public Image overlay;

    private void Start()
    {
        SetupButtonListeners();
        LoadSettings();
        EnhanceMainMenuUI();
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMainMenuMusic();
        }
        
        if (titleText != null)
        {
            StartCoroutine(AnimateTitle());
        }
        
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        
        if (overlay != null)
            overlay.gameObject.SetActive(false);
    }

    private void EnhanceMainMenuUI()
    {
        // 增强标题文字
        if (titleText != null)
        {
            Shadow titleShadow = titleText.gameObject.GetComponent<Shadow>();
            if (titleShadow == null)
            {
                titleShadow = titleText.gameObject.AddComponent<Shadow>();
                titleShadow.effectColor = new Color(0f, 0.3f, 0.6f, 0.7f);
                titleShadow.effectDistance = new Vector2(3, -3);
            }

            Outline titleOutline = titleText.gameObject.GetComponent<Outline>();
            if (titleOutline == null)
            {
                titleOutline = titleText.gameObject.AddComponent<Outline>();
                titleOutline.effectColor = new Color(0.05f, 0.1f, 0.2f, 0.5f);
                titleOutline.effectDistance = new Vector2(2, 2);
            }
        }

        // 增强所有主菜单按钮
        Button[] menuButtons = { startButton, levelSelectButton, settingsButton, quitButton };
        foreach (Button btn in menuButtons)
        {
            if (btn == null) continue;

            Image btnImg = btn.GetComponent<Image>();
            if (btnImg != null)
            {
                btnImg.color = new Color(0.08f, 0.12f, 0.18f, 0.92f);
            }

            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.08f, 0.12f, 0.18f, 0.92f);
            colors.highlightedColor = new Color(0.12f, 0.22f, 0.35f, 0.98f);
            colors.pressedColor = new Color(0.10f, 0.25f, 0.45f, 1f);
            colors.fadeDuration = 0.15f;
            btn.colors = colors;

            Text btnText = btn.GetComponentInChildren<Text>();
            if (btnText != null)
            {
                btnText.fontStyle = FontStyle.Bold;
                Shadow btnShadow = btnText.gameObject.GetComponent<Shadow>();
                if (btnShadow == null)
                {
                    btnShadow = btnText.gameObject.AddComponent<Shadow>();
                    btnShadow.effectColor = new Color(0f, 0.2f, 0.4f, 0.5f);
                    btnShadow.effectDistance = new Vector2(1, -1);
                }
            }
        }

        // 增强设置面板背景
        if (settingsBackground != null)
        {
            settingsBackground.color = new Color(0.04f, 0.06f, 0.10f, 0.97f);
        }

        if (panelBackground != null)
        {
            panelBackground.color = new Color(0.04f, 0.06f, 0.10f, 0.95f);
        }

        // 增强音量标签
        Text[] volumeLabels = { masterVolumeLabel, musicVolumeLabel, sfxVolumeLabel };
        foreach (Text lbl in volumeLabels)
        {
            if (lbl == null) continue;
            lbl.fontStyle = FontStyle.Bold;
            Shadow s = lbl.gameObject.GetComponent<Shadow>();
            if (s == null)
            {
                s = lbl.gameObject.AddComponent<Shadow>();
                s.effectColor = new Color(0f, 0.15f, 0.3f, 0.5f);
                s.effectDistance = new Vector2(1, -1);
            }
        }

        Debug.Log("[MainMenuManager] UI样式增强完成");
    }

    private System.Collections.IEnumerator AnimateTitle()
    {
        float t = 0;
        while (t < 2f)
        {
            t += Time.deltaTime;
            float scale = Mathf.Lerp(0.8f, 1f, Mathf.SmoothStep(0, 1, t / 2f));
            titleText.transform.localScale = new Vector3(scale, scale, 1);
            yield return null;
        }
    }

    private void SetupButtonListeners()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(StartGame);
            AddButtonHoverEffect(startButton);
        }

        if (levelSelectButton != null)
        {
            levelSelectButton.onClick.AddListener(OpenLevelSelect);
            AddButtonHoverEffect(levelSelectButton);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OpenSettings);
            AddButtonHoverEffect(settingsButton);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
            AddButtonHoverEffect(quitButton);
        }

        if (settingsBackButton != null)
        {
            settingsBackButton.onClick.AddListener(CloseSettings);
            AddButtonHoverEffect(settingsBackButton);
        }

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.onValueChanged.AddListener((value) =>
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.SetMasterVolume(value);
                UpdateVolumeLabels();
            });
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.AddListener((value) =>
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.SetMusicVolume(value);
                UpdateVolumeLabels();
            });
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.onValueChanged.AddListener((value) =>
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.SetSFXVolume(value);
                UpdateVolumeLabels();
            });
        }
    }

    private void AddButtonHoverEffect(Button button)
    {
        if (button == null) return;
        
        EventTrigger trigger = button.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = button.gameObject.AddComponent<EventTrigger>();
        
        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            Color originalColor = image.color;
            Color hoverColor = new Color(originalColor.r * 1.2f, originalColor.g * 1.2f, originalColor.b * 1.2f, originalColor.a);
            
            EventTrigger.Entry enterEntry = new EventTrigger.Entry();
            enterEntry.eventID = EventTriggerType.PointerEnter;
            enterEntry.callback.AddListener((data) =>
            {
                image.color = hoverColor;
                button.transform.localScale = new Vector3(1.05f, 1.05f, 1);
            });
            trigger.triggers.Add(enterEntry);
            
            EventTrigger.Entry exitEntry = new EventTrigger.Entry();
            exitEntry.eventID = EventTriggerType.PointerExit;
            exitEntry.callback.AddListener((data) =>
            {
                image.color = originalColor;
                button.transform.localScale = Vector3.one;
            });
            trigger.triggers.Add(exitEntry);
        }
    }

    private void LoadSettings()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.value = SaveManager.MasterVolume;
        if (musicVolumeSlider != null)
            musicVolumeSlider.value = SaveManager.MusicVolume;
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = SaveManager.SFXVolume;
        
        UpdateVolumeLabels();
    }

    private void UpdateVolumeLabels()
    {
        if (masterVolumeLabel != null)
            masterVolumeLabel.text = $"总音量: {Mathf.Round(masterVolumeSlider.value * 100)}%";
        if (musicVolumeLabel != null)
            musicVolumeLabel.text = $"音乐: {Mathf.Round(musicVolumeSlider.value * 100)}%";
        if (sfxVolumeLabel != null)
            sfxVolumeLabel.text = $"音效: {Mathf.Round(sfxVolumeSlider.value * 100)}%";
    }

    private void StartGame()
    {
        GameData.levelId = 1;
        GameData.EnterGameDirectly = false;
        SceneManager.LoadScene("Game");
    }

    private void OpenLevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    private void OpenSettings()
    {
        if (overlay != null)
        {
            overlay.gameObject.SetActive(true);
            overlay.color = new Color(0, 0, 0, 0);
            StartCoroutine(FadeInOverlay(0.5f));
        }
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            settingsPanel.transform.localScale = new Vector3(0.8f, 0.8f, 1);
            CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
            if (cg != null)
                cg.alpha = 0;
            StartCoroutine(AnimatePanelOpen(settingsPanel.transform));
        }
    }

    private void CloseSettings()
    {
        if (overlay != null)
            StartCoroutine(FadeOutOverlay(0.3f));
        
        if (settingsPanel != null)
            StartCoroutine(AnimatePanelClose(settingsPanel.transform));
    }

    private System.Collections.IEnumerator FadeInOverlay(float duration)
    {
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            overlay.color = new Color(0, 0, 0, Mathf.Lerp(0, 0.6f, t / duration));
            yield return null;
        }
    }

    private System.Collections.IEnumerator FadeOutOverlay(float duration)
    {
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            overlay.color = new Color(0, 0, 0, Mathf.Lerp(0.6f, 0, t / duration));
            yield return null;
        }
        overlay.gameObject.SetActive(false);
    }

    private System.Collections.IEnumerator AnimatePanelOpen(Transform panel)
    {
        float t = 0;
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            float progress = Mathf.SmoothStep(0, 1, t / 0.3f);
            panel.localScale = Vector3.Lerp(new Vector3(0.8f, 0.8f, 1), Vector3.one, progress);
            
            if (cg != null)
                cg.alpha = Mathf.Lerp(0, 1, progress);
            
            yield return null;
        }
    }

    private System.Collections.IEnumerator AnimatePanelClose(Transform panel)
    {
        float t = 0;
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        
        while (t < 0.2f)
        {
            t += Time.deltaTime;
            float progress = Mathf.SmoothStep(0, 1, t / 0.2f);
            panel.localScale = Vector3.Lerp(Vector3.one, new Vector3(0.8f, 0.8f, 1), progress);
            
            if (cg != null)
                cg.alpha = Mathf.Lerp(1, 0, progress);
            
            yield return null;
        }
        
        panel.gameObject.SetActive(false);
    }

    private void QuitGame()
    {
        Debug.Log("[MainMenu] 退出游戏");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
