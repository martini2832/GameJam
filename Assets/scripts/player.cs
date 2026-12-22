using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float jumpGravity = 3f;
    private Rigidbody rb;
    private bool isGrounded;
    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float mouseSensitivity = 200f;

    private float xRotation = 0f;
    [Header("Health")]
    [SerializeField] private int health = 100;
    [Header("Dash")]
    [SerializeField] private float dashSpeed = 10f;
    [SerializeField] private float dashDuration = 0.2f;
    private bool hasKey = false;
    private bool isDashing = false;
    [Header("Death UI")]
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private TMP_Text countdownText;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void Update()
    {
        CameraLook();
        Jump();
        DashInput();
        
    }
    private void CameraLook()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        mouseX *= mouseSensitivity * Time.deltaTime;
        mouseY *= mouseSensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
    private void FixedUpdate()
    {
        if (isDashing)
        {
            return;
        }
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction =transform.forward * vertical +transform.right * horizontal;

        direction = Vector3.ClampMagnitude(direction, 1f);

        direction *= speed;

        rb.linearVelocity = new Vector3(
            direction.x,
            rb.linearVelocity.y,direction.z);
        if (rb.linearVelocity.y > 0)
        {
            rb.linearVelocity +=
                Vector3.up *
                Physics.gravity.y *
                (jumpGravity - 1f) *
                Time.fixedDeltaTime;
        }

        else if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity +=
                Vector3.up *
                Physics.gravity.y *
                (fallMultiplier - 1f) *
                Time.fixedDeltaTime;
        }
    }
    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            
                rb.AddForce(Vector3.up * jumpForce,ForceMode.Impulse);
            
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
    }
    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
    private void DashInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (!isDashing)
            {
                Dash();
            }
        }
    }
    private void Dash()
    {
        isDashing = true;
        Vector3 dashDirection = transform.forward;
        dashDirection.y = 0f;
        dashDirection.Normalize();
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(dashDirection * dashSpeed,ForceMode.VelocityChange);
        Invoke(nameof(StopDash),dashDuration);
    }
    private void StopDash()
    {
        isDashing = false;
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        PlayerPrefs.SetInt("Deaths", PlayerPrefs.GetInt("Deaths", 0) + 1);
        PlayerPrefs.Save();
        gameObject.SetActive(false);
        Invoke(nameof(Restart),0.2f);
    }
    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void GetKey()
    {
        hasKey = true;
        Debug.Log("player has a key");

    }
    public bool HasKey()
    {
        return hasKey;
    }
}