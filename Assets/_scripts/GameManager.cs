using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Round Settings")]
    public float roundDuration = 60f;
    public float resultsDisplayDuration = 5f; 

    [Header("Clear Bonus")]
    public int clearBonusPoints = 50;
    public TMP_Text bonusPopupText; 
    public float bonusPopupDuration = 1.5f;

    [Header("References")]
    public TargetSpawner targetSpawner;

    [Header("UI - Start Screen")]
    public GameObject startPanel;
    public TMP_Text startHighScoreText;

    [Header("UI - In-Round HUD")]
    public GameObject hudPanel;
    public TMP_Text timerText;
    public TMP_Text scoreText;

    [Header("UI - End Screen")]
    public GameObject endPanel;
    public TMP_Text finalScoreText;
    public TMP_Text endHighScoreText;

    private const string HighScoreKey = "HighScore";

    private float timeRemaining;
    private bool roundActive = false;
    private bool acceptingStart = false;
    private Coroutine bonusPopupRoutine;

    private void Start()
    {
        ShowStartScreen();

        if (targetSpawner != null)
        {
            targetSpawner.OnAllTargetsCleared += HandleAllTargetsCleared;
        }
    }

    private void Update()
    {
        if (!roundActive) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndRound();
        }

        if (timerText != null)
        {
            timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
        }

        if (scoreText != null)
        {
            scoreText.text = ScoreManager.score.ToString();
        }
    }

    public void StartRound()
    {
        if (!acceptingStart) return;
        acceptingStart = false;

        ScoreManager.score = 0;
        timeRemaining = roundDuration;
        roundActive = true;

        if (startPanel != null) startPanel.SetActive(false);
        if (endPanel != null) endPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);

        if (targetSpawner != null) targetSpawner.StartSpawning();
    }

    private void HandleAllTargetsCleared()
    {
        if (!roundActive) return;

        ScoreManager.score += clearBonusPoints;

        if (bonusPopupText != null)
        {
            if (bonusPopupRoutine != null)
            {
                StopCoroutine(bonusPopupRoutine);
            }
            bonusPopupRoutine = StartCoroutine(ShowBonusPopup());
        }
    }

    private System.Collections.IEnumerator ShowBonusPopup()
    {
        bonusPopupText.text = "+" + clearBonusPoints + " BONUS!";
        bonusPopupText.gameObject.SetActive(true);
        yield return new WaitForSeconds(bonusPopupDuration);
        bonusPopupText.gameObject.SetActive(false);
        bonusPopupRoutine = null;
    }

    private void EndRound()
    {
        roundActive = false;

        if (targetSpawner != null) targetSpawner.StopSpawning();
        if (hudPanel != null) hudPanel.SetActive(false);

        int finalScore = ScoreManager.score;
        int savedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (finalScore > savedHighScore)
        {
            savedHighScore = finalScore;
            PlayerPrefs.SetInt(HighScoreKey, savedHighScore);
            PlayerPrefs.Save();
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = "Score: " + finalScore;
        }

        if (endHighScoreText != null)
        {
            endHighScoreText.text = "High Score: " + savedHighScore;
        }

        if (endPanel != null) endPanel.SetActive(true);
        Invoke(nameof(ShowStartScreen), resultsDisplayDuration);
    }

    private void ShowStartScreen()
    {
        if (startPanel != null) startPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
        if (endPanel != null) endPanel.SetActive(false);

        int savedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (startHighScoreText != null)
        {
            startHighScoreText.text = "High Score: " + savedHighScore;
        }

        acceptingStart = true;
    }

    private void OnDestroy()
    {
        if (targetSpawner != null)
        {
            targetSpawner.OnAllTargetsCleared -= HandleAllTargetsCleared;
        }
    }
}