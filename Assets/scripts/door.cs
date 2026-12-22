using UnityEngine;
using UnityEngine.SceneManagement;
public class door : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player playerScript = collision.gameObject.GetComponent<player>();
            if(playerScript != null )
            {
                if (playerScript.HasKey())
                {
                    
                    SceneManager.LoadScene("room2");
                    GameTimer.Instance.SaveTime();
                }
                else
                {
                    Debug.Log("you need a key");
                }
            }
        }
    }
}
