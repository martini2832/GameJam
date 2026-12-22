using UnityEngine;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance;

    private float startTime;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            startTime = Time.time;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveTime()
    {
        float totalTime = Time.time - startTime;

        PlayerPrefs.SetFloat("TotalTime", totalTime);
        PlayerPrefs.Save();
    }
}