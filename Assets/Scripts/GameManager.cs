
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class GameManager : MonoBehaviour
{
    public static GameManager gameManager;
    public int timeToEnd;

    public TMP_Text timeText; 

    bool gamePaused = false;
    bool endGame = false;
    bool win = false;

    public int points = 0;

    public int redKey = 0;
    public int greenKey = 0;
    
    public int goldKey = 0;

    public void AddPoints(int point)
    {
        points += point;
    }

    public void AddKey(KeyColor color)
    {
        if(color == KeyColor.Gold) goldKey++;
        else if(color == KeyColor.Green) greenKey++;
        else if (color == KeyColor.Red) redKey++;
    }

    public void AddTime(int addTime)
    {
        timeToEnd += addTime;
    }

    public void FreezeTime(int freeze)
    {
        CancelInvoke("Stopper");
        InvokeRepeating("Stopper", freeze, 1);
    }

    void Start()
    {
        if (gameManager == null)
        {
            gameManager = this;
        }

        if (timeToEnd <= 0)
        {
            timeToEnd = 100;
        }

        Debug.Log("Time: " + timeToEnd + " s");
        InvokeRepeating("Stopper", 2, 1);
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (gamePaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        timeText.text = "Czas: " + timeToEnd + " s";
    }

    void PickUpCheck()
    {
        if(Keyboard.current.lKey.wasPressedThisFrame)
        {
            Debug.Log("Actual Time: " + timeToEnd);
            Debug.Log($"Key red: {redKey} green: {greenKey} gold {goldKey}");
            Debug.Log($"Points: {points}");
        }
    }

    void Stopper()
    {
        timeToEnd--;
        Debug.Log("Time: " + timeToEnd + " s");

        if (timeToEnd <= 0)
        {
            timeToEnd = 0;
            endGame = true;
        }

        if (endGame)
        {
            EndGame();
        }
    }

    public void PauseGame()
    {
        Debug.Log("Pause Game");
        Time.timeScale = 0f;
        gamePaused = true;
    }

    public void ResumeGame()
    {
        Debug.Log("Resume Game");
        Time.timeScale = 1f;
        gamePaused = false;
    }

    public void EndGame()
    {
        CancelInvoke("Stopper");

        if (win)
        {
            Debug.Log("You Win!!! Reload?");
        }
        else
        {
            Debug.Log("You Lose!!! Reload?");
        }
    }
}
