using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// to manage the full scene
using UnityEngine.SceneManagement;
// this brings in UI classes such as Text
using UnityEngine.UI;


public class LogicScript : MonoBehaviour
{
    public int playersFruits;
    public int playersCaughtBirds;
    public int playerScore;
    //public Text scoreText;
    //public GameObject gameOverScreen;
    //public AudioSource dingSFX;
    //public AudioSource buzzerSFX;

    public Text scoreText;
    public Text birdScoreText;

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void GameOver()
    {
        //gameOverScreen.SetActive(true);
    }

    public void CloseGame()
    {
        Application.Quit();
    }

    public void UpdateScore()
    {
        scoreText.text = playersFruits.ToString();
    }

    public void AddBirdToScore()
    {
        playersCaughtBirds++;
        birdScoreText.text = playersCaughtBirds.ToString();
    }
}
