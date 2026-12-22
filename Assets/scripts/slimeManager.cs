using UnityEngine;
using TMPro;

public class SlimeManager : MonoBehaviour
{

    [SerializeField] private slime slime;
    [SerializeField] private float timeBeforeSlime = 10f;
    [SerializeField] private float slimeDuration = 5f;
    private float timer;
    [SerializeField] private TMP_Text slimeTimerText;
    
    private bool slimeActive = false;
    public float Timer
    {
        get { return timer; }
    }
    private void Start()
    {
        timer = timeBeforeSlime;
        slime.SetSlimeActive(false);
    }


    private void Update()
    {
        timer -= Time.deltaTime;
        int seconds = Mathf.CeilToInt(timer);
        if (!slimeActive)
        {
            slimeTimerText.text = "SLIME IN: " + seconds;
        }
        else
        {
            slimeTimerText.text = "SLIME! " + seconds;
        }
        if (timer <= 0f)
        {
            if (!slimeActive)
            {
                StartSlime();
            }
            else
            {
                StopSlime();
            }
        }
        
    }


    private void StartSlime()
    {
        slimeActive = true;
        slime.SetSlimeActive(true);
        timer = slimeDuration;
        
    }


    private void StopSlime()
    {
        slimeActive = false;
        slime.SetSlimeActive(false);
        timer = timeBeforeSlime;
        
    }
    
}
