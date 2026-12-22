using UnityEngine;

public class pausePanel : MonoBehaviour
{
    [SerializeField] private GameObject PausePanel;
    [SerializeField] private Animator pauseAnimator;
    private bool _isPaused = false;

    private void Start()
    {
        PausePanel.SetActive(false);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
       
        if (Input.GetKeyDown(KeyCode.Escape))
        {
           
            if (_isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        _isPaused = true;
        PausePanel.SetActive(true);
        pauseAnimator.Play("PauseSlideIn", 0, 0f);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        _isPaused = false;
        
        pauseAnimator.Play("PauseSlideOut", 0, 0f);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
