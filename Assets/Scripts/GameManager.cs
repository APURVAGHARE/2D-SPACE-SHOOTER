using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject playButton;
    public GameObject playerShip;
    public GameObject enemySpawner; // Reference to our enemy spawner
    public GameObject GameOverGO; // Reference to the game over image
    public GameObject scoreUITextGO; // Reference to the score text UI game object
    public GameObject TimeCounterGO; // Reference to the time counter game object
    public GameObject GameName; // Reference to the game name object (GameName)

    private bool isFirstPlay = true; // Track if this is the first time playing

    public enum GameManagerState
    {
        Opening,
        Gameplay,
        GameOver,
    }

    GameManagerState GMState;

    void Start()
    {
        GMState = GameManagerState.Opening;
        UpdateGameManagerState();
    }

    void UpdateGameManagerState()
    {
        switch (GMState)
        {
            case GameManagerState.Opening:
                GameOverGO.SetActive(false);
                playButton.SetActive(true);

                // Show game name only if this is the first time playing
                if (isFirstPlay)
                {
                    GameName.SetActive(true);
                }
                else
                {
                    GameName.SetActive(false);
                }
                break;

            case GameManagerState.Gameplay:
                scoreUITextGO.GetComponent<GameScore>().Score = 0;
                playButton.SetActive(false);
                playerShip.GetComponent<PlayerControl>().Init();

                TimeCounterGO.GetComponent<TimeCounter>().StartTimeCounter();

                enemySpawner.GetComponent<EnemySpawner>().ScheduleEnemySpawner();

                GameName.SetActive(false); // Hide the game name during gameplay
                break;

            case GameManagerState.GameOver:
                TimeCounterGO.GetComponent<TimeCounter>().StopTimeCounter();
                enemySpawner.GetComponent<EnemySpawner>().UnscheduleEnemySpawner();
                GameOverGO.SetActive(true);

                Invoke("ChangeToOpeningState", 3f); // Delay before returning to the opening state
                break;
        }
    }

    public void SetGameManagerState(GameManagerState state)
    {
        GMState = state;
        UpdateGameManagerState();
    }

    public void StartGamePlay()
    {
        Debug.Log("Play button clicked!");
        GMState = GameManagerState.Gameplay;
        isFirstPlay = false; // Mark that the first play has already happened
        UpdateGameManagerState();
    }


    public void ChangeToOpeningState()
    {
        SetGameManagerState(GameManagerState.Opening);
    }
}
