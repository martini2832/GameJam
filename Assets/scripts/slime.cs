using UnityEngine;

public class slime : MonoBehaviour
{
    private bool isActive = false;
    private void Start()
    {
        SetSlimeActive(false);
    }


    public void SetSlimeActive(bool active)
    {
        isActive = active;

        
        GetComponent<Renderer>().enabled = active;
        GetComponent<Collider>().enabled = active;
    }


    private void OnTriggerStay(Collider other)
    {
        if (!isActive)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
           
            player playerScript = other.GetComponent<player>();

            if (playerScript != null)
            {
                playerScript.TakeDamage(100);
            }
        }
    }
}
