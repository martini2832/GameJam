using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class FinishMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text deathsText;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        float time = PlayerPrefs.GetFloat("TotalTime", 0f);
        int deaths = PlayerPrefs.GetInt("Deaths", 0);

        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        timeText.text = "total time: " + minutes + ":" + seconds.ToString("00");
        deathsText.text = "deaths: " + deaths;
    }

    public void RestartGame()
    {
        PlayerPrefs.SetInt("Deaths", 0);
        PlayerPrefs.SetFloat("TotalTime", 0f);
        PlayerPrefs.Save();

        SceneManager.LoadScene("MainMenu");
    }
}