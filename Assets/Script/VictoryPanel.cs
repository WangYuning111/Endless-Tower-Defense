using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VictoryPanel : MonoBehaviour
{
    public static VictoryPanel Instance { get; private set; }

    public GameObject panel;
    
    [Header("UI Elements")]
    public Text scoreText;
    public Text timeText;
    public Text killsText;
    public Text hpText;
    public Text rewardText;
    public Image[] starImages;
    public Button nextButton;
    public Button restartButton;
    public Button menuButton;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(OnNextLevel);
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestart);
        }

        if (menuButton != null)
        {
            menuButton.onClick.AddListener(OnReturnToMenu);
        }
    }

    public void ShowResult()
    {
        if (scoreText != null)
            scoreText.text = $"得分: {CalculateScore()}";
        if (timeText != null)
            timeText.text = $"用时: {Mathf.Floor(GameData.time / 60)}分{Mathf.Floor(GameData.time % 60)}秒";
        if (killsText != null)
            killsText.text = $"击杀: {GameData.killCount}";
        if (hpText != null)
            hpText.text = $"剩余血量: {Mathf.Ceil(GameData.homeHP)}/{GameData.maxHomeHP}";

        int reward = 100 + GameData.levelId * 50;
        GameData.coins += reward;
        if (rewardText != null)
            rewardText.text = $"奖励: +{reward}金币";

        gameObject.SetActive(true);
        if (panel != null)
            panel.SetActive(true);

        int stars = CalculateStars();
        SaveManager.SaveLevelProgress(GameData.levelId, Mathf.CeilToInt(CalculateScore()), stars);

        if (GameData.levelId >= 5 && nextButton != null)
        {
            nextButton.interactable = false;
            Image btnImage = nextButton.GetComponent<Image>();
            if (btnImage != null)
                btnImage.color = Color.gray;
        }

        StartCoroutine(ShowStarsAnimation(stars));
    }

    private float CalculateScore()
    {
        float hpPercentage = (GameData.homeHP / GameData.maxHomeHP) * 100;
        float timeBonus = Mathf.Max(0, 1000 - GameData.time * 2);
        float killBonus = GameData.killCount * 50;
        float hpBonus = hpPercentage * 10;
        return killBonus + hpBonus + timeBonus;
    }

    private int CalculateStars()
    {
        float hpPercentage = (GameData.homeHP / GameData.maxHomeHP) * 100;
        return hpPercentage > 80 ? 3 : hpPercentage > 40 ? 2 : 1;
    }

    private System.Collections.IEnumerator ShowStarsAnimation(int stars)
    {
        if (starImages == null) yield break;
        
        for (int i = 0; i < stars && i < starImages.Length; i++)
        {
            if (starImages[i] == null) continue;
            
            starImages[i].transform.localScale = Vector3.zero;
            starImages[i].enabled = true;

            float timer = 0;
            while (timer < 0.5f)
            {
                timer += Time.deltaTime;
                float t = Mathf.Clamp01(timer / 0.5f);
                starImages[i].transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, Mathf.SmoothStep(0, 1, t));
                yield return null;
            }

            yield return new WaitForSeconds(0.2f);
        }
    }

    private void OnNextLevel()
    {
        GameData.levelId++;
        SceneManager.LoadScene("Game");
    }

    private void OnRestart()
    {
        SceneManager.LoadScene("Game");
    }

    private void OnReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
