
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class UIManager : MonoBehaviour
{
    public AudioSource clickSound;
    public GameObject mainMenu;
    public GameObject UIcamera;
    public TextMeshProUGUI highScoreText;
    public UnityEngine.UI.Image onIcon;
    public UnityEngine.UI.Image offIcon;
    public bool isSFXOn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (PlayerPrefs.GetFloat("volume") != 0.0f)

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
        Time.timeScale = 0f;
        mainMenu.gameObject.SetActive(true);
        UIcamera.SetActive(true);

        if (PlayerPrefs.GetInt("HighestScore") != null)
        {
            highScoreText.text = "Highest Score:" + PlayerPrefs.GetInt("HighestScore").ToString();
        }
        else
        {
            PlayerPrefs.SetInt("HighestScore", 0);
            highScoreText.text = "Highest Score:" + PlayerPrefs.GetInt("HighestScore").ToString();
        }
    }
    void Awake()
    {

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
    public void StartGame()
    {
        Debug.Log("StartGame button clicked");

        clickSound.Play();
        UIcamera.SetActive(false);
        SceneManager.LoadScene("asdasdasd");
        Time.timeScale = 1f;
        mainMenu.gameObject.SetActive(false);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    // Update is called once per frame
    void Update()
    {

    }
}
