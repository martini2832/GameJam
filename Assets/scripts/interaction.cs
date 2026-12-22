using UnityEngine;
using TMPro;
public class interaction : MonoBehaviour
{

    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 10f;
    [SerializeField] private TMP_Text interactionHint;
    [SerializeField] private float hintDistance = 10f;

    private void Update()
    {
        ShowInteractionHint();
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryOpenCabinet();
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            TryPickupKey();
        }
    }

    private void TryOpenCabinet()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, interactionDistance))
        {
            Cabinet cabinet = hit.collider.GetComponentInParent<Cabinet>();

            if (cabinet != null)
            {
                cabinet.ToggleCabinet();
            }
        }
    }

    private void TryPickupKey()
    {
        Ray ray = new Ray(playerCamera.transform.position,playerCamera.transform.forward);

        RaycastHit[] hits = Physics.SphereCastAll(ray,0.2f,interactionDistance);

        foreach (RaycastHit hit in hits)
        {
            numbersPick number =hit.collider.GetComponentInParent<numbersPick>();

            if (number != null)
            {
                number.Collect();
                return;
            }
            Key key = hit.collider.GetComponentInParent<Key>();

            if (key != null)
            {
                key.Pickup();
                return;
            }
        }
    }
    private void ShowInteractionHint()
    {
        Ray ray = new Ray(playerCamera.transform.position,playerCamera.transform.forward);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, hintDistance))
        {
            Cabinet cabinet = hit.collider.GetComponentInParent<Cabinet>();

            if (cabinet != null)
            {
                interactionHint.text = "open - E";
                return;
            }

            Key key = hit.collider.GetComponentInParent<Key>();

            if (key != null)
            {
                interactionHint.text = "pick up - Y";
                return;
            }

            numbersPick number =hit.collider.GetComponentInParent<numbersPick>();

            if (number != null)
            {
                interactionHint.text = "pick up - Y";
                return;
            }
        }

        interactionHint.text = "";
    }
}