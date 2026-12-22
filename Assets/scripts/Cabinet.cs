using UnityEngine;

public class Cabinet : MonoBehaviour
{
    [Header("Door")]
    [SerializeField] private Transform door;
    [SerializeField] private float openAngle = 90f;

    [SerializeField] private float openSpeed = 5f;
    private bool isOpen = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Start()
    {
        closedRotation = door.localRotation;

        openRotation = closedRotation *Quaternion.Euler(0f, openAngle, 0f);
    }

    private void Update()
    {
        if (isOpen)
        {
            door.localRotation = Quaternion.Lerp(door.localRotation,openRotation,openSpeed * Time.deltaTime);
        }
        else
        {
            door.localRotation = Quaternion.Lerp(door.localRotation,closedRotation,openSpeed * Time.deltaTime);
        }
    }

    public void ToggleCabinet()
    {
        isOpen = !isOpen;
    }
}