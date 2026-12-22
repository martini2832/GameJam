using UnityEngine;

public class numbersPick : MonoBehaviour
{
    private bool collected = false;

    public void Collect()
    {
        if (collected)return;

        collected = true;

        NumberManager manager =FindFirstObjectByType<NumberManager>();

        if (manager != null)
        {
            manager.CollectNumber();
        }

        Destroy(gameObject);
    }
}
