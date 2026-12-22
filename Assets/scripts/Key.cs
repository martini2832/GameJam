using UnityEngine;

public class Key : MonoBehaviour
{
    public void Pickup()
    {
        player playerScript = FindFirstObjectByType<player>();

        if (playerScript != null)
        {
            playerScript.GetKey();
            HintManager hintManager = FindFirstObjectByType<HintManager>();

            if (hintManager != null)
            {
                hintManager.FinalKeyFound();
            }
            Destroy(gameObject);
        }
    }
}