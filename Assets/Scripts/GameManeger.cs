using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
public class GameManeger : MonoBehaviour
{

    public int score;
    public GameObject highScoreEffect;
    public AudioSource highScoreSound;
    public bool isEffectTrigered = false;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;
    public GameObject gamePanel;
    public GameObject FinishMenu;
    private float timer = 0f;
    public GameObject[] targets;
    public float difficultyIncreaseInterval = 10f;
    public GameObject pauseMenu;
    public AudioSource hitSound;
    public AudioSource clickSound;
    public Image onIcon;
    public Image offIcon;
    public bool isSFXOn = true;

    public void PlayHitSound()
    {
        hitSound.Play();
    }
    public void PlayClickSound()
    {
        clickSound.Play();
    }
    public void DisableVolume()
    {
        if (isSFXOn)
        {
            PlayerPrefs.SetFloat("volume", 0f);
            PlayerPrefs.Save();
            onIcon.enabled = false;
            offIcon.enabled = true;
            isSFXOn = false;
            AudioListener.volume = 0f;
        }
        else
        {    
            PlayerPrefs.SetFloat("volume", 1f);
            PlayerPrefs.Save();
            onIcon.enabled = true;
            offIcon.enabled = false;
            isSFXOn = true;
            AudioListener.volume = 1f;
        }

    }
    public void PauseGame()
    {
        if (pauseMenu.activeSelf)
        {
            PlayClickSound();
            ContinueGame();
            return;
        }
        else
        {
            PlayClickSound();
            gamePanel.gameObject.SetActive(false);
            pauseMenu.gameObject.SetActive(true);
            Time.timeScale = 0;
        }

    }
    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("asdasdasd");
        score = 0;

    }
    public void EndTheGame()
    {
        Time.timeScale = 0;
        FinishMenu.gameObject.SetActive(true);
        gamePanel.gameObject.SetActive(false);
        scoreText.gameObject.SetActive(false);
        finalScoreText.text = " You Lost \nFinal Score: " + score.ToString();
        HighestScoreUpdate(score);


    }
    public void HighestScoreUpdate(int newScore)
    {
        if (score > PlayerPrefs.GetInt("HighestScore"))
        {
            PlayerPrefs.SetInt("HighestScore", score);
            PlayerPrefs.Save();
        }
    }
    public void ToMainMenu()
    {


        gamePanel.gameObject.SetActive(false);
        FinishMenu.gameObject.SetActive(false);
        scoreText.gameObject.SetActive(false);
        Time.timeScale = 0;
        score = 0;
        SceneManager.LoadScene("UıElements");
    }
    public void AddScore(int points)
    {
        score += points;
        scoreText.text = "Score: " + score.ToString();
    }


    public void ContinueGame()
    {
        pauseMenu.gameObject.SetActive(false);
        gamePanel.gameObject.SetActive(true);
        Time.timeScale = 1;
    }
    void Start()
    {
        scoreText.gameObject.SetActive(true);
        score = 0;
        scoreText.text = "Score: " + score.ToString();
        gamePanel.gameObject.SetActive(true);
        pauseMenu.gameObject.SetActive(false);
        if (PlayerPrefs.GetFloat("volume") == null)
        {
            PlayerPrefs.SetFloat("volume", 1f);
            PlayerPrefs.Save();
        }
        if (PlayerPrefs.GetFloat("volume")!=0)
        {
            PlayerPrefs.SetFloat("volume", 1f);
            PlayerPrefs.Save();
            onIcon.enabled = false;
            offIcon.enabled = true;
            isSFXOn = false;
        }
        else
        {
            PlayerPrefs.SetFloat("volume", 0f);
            PlayerPrefs.Save();
            onIcon.enabled = true;
            offIcon.enabled = false;
            isSFXOn = true;
        }


    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= difficultyIncreaseInterval)
        {
            timer = 0f;
            GameObject[] bombs = GameObject.FindGameObjectsWithTag("Bomb");
            if (bombs != null)
            {
                foreach (GameObject bomb in bombs)
                {
                    BombController bc = bomb.GetComponent<BombController>();
                    bc.IncreaseDifficulty();
                }
            }
            // find the TargetMechanics instance and call IncreaseDifficulty safely
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Target");
            if (enemies != null)
            {
                foreach (GameObject enemy in enemies)
                {
                    TargetMechanics tm = enemy.GetComponent<TargetMechanics>();


                    tm.IncreaseDifficulty();

                }
            }
            else
            {
                Debug.LogWarning("TargetMechanics not found in scene. Cannot increase difficulty.");
            }
        }

        if (score > PlayerPrefs.GetInt("HighestScore"))
        {
            StartCoroutine(HighScoreEffect());
        }

    }
    IEnumerator HighScoreEffect()
    {
        if (isEffectTrigered)
        {
            yield break;
        }
        isEffectTrigered = true;
        highScoreSound.Play();
        highScoreEffect.SetActive(true);
        yield return new WaitForSeconds(5);
        highScoreEffect.SetActive(false);
        yield break;
}
}

