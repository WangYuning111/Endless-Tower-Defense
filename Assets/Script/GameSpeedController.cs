using UnityEngine;
using UnityEngine.UI;

public class GameSpeedController : MonoBehaviour
{
    public Button speedButton;
    public Text speedText;

    private float[] speeds = { 1f, 2f };
    private int currentSpeedIndex = 0;

    private void Start()
    {
        currentSpeedIndex = SaveManager.GameSpeed >= 2f ? 1 : 0;
        UpdateSpeedDisplay();
        
        if (speedButton != null)
        {
            speedButton.onClick.AddListener(ToggleSpeed);
        }
    }

    public void ToggleSpeed()
    {
        currentSpeedIndex = (currentSpeedIndex + 1) % speeds.Length;
        SetSpeed(speeds[currentSpeedIndex]);
    }

    public void SetSpeed(float speed)
    {
        GameData.gameSpeed = speed;
        
        if (Time.timeScale > 0)
        {
            Time.timeScale = speed;
        }
        
        SaveManager.GameSpeed = speed;
        UpdateSpeedDisplay();
        
        Debug.Log($"[GameSpeedController] 游戏速度已设置为 {speed}x");
    }

    private void UpdateSpeedDisplay()
    {
        if (speedText != null)
        {
            speedText.text = $"{GameData.gameSpeed}x";
        }
    }

    public void ResetSpeed()
    {
        SetSpeed(1f);
    }
}
