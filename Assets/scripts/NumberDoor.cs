using UnityEngine;

public class NumberDoor : MonoBehaviour
{
    [SerializeField] private NumberManager numberManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (numberManager.HasAllNumbers())
        {
            gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("треба номерки найти");
        }
    }
}