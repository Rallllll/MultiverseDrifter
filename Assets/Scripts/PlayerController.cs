using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputAction MoveAction;
    Rigidbody2D rigidbody2d;
    Vector2 move;

    public int maxHealth = 5;
    public int currentHealth = 1;

    public float timeInvincible = 2.0f;
    bool isInvincible;
    float damageCooldown;

    public float baseSpeed = 10.0f;   // Tốc độ gốc
    public float currentSpeed = 10.0f; // Tốc độ hiện tại

    void Start()
    {
        MoveAction.Enable();
        rigidbody2d = GetComponent<Rigidbody2D>();
        currentSpeed = baseSpeed;
    }

    void Update()
    {
        move = MoveAction.ReadValue<Vector2>();
        if (isInvincible)
        {
            damageCooldown -= Time.deltaTime;
            if (damageCooldown < 0)
            {
                isInvincible = false;
            }
        }
    }
    void FixedUpdate()
    {
        Vector2 position = (Vector2)rigidbody2d.position + move * currentSpeed * Time.deltaTime;
        rigidbody2d.MovePosition(position);
    }
    public void ChangeHealth(int amount)
    {
        if (amount < 0)
        {
            if (isInvincible)
            {
                return;
            }
            isInvincible = true;
            damageCooldown = timeInvincible;
        }
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        Debug.Log(currentHealth + "/" + maxHealth);
    }
    // Tạm thời cho tốc độ về 0 để đứng im
    public void DisableMovement()
    {
        currentSpeed = 0f;
    }

    // Trả lại tốc độ gốc để chạy tiếp
    public void EnableMovement()
    {
        currentSpeed = baseSpeed;
    }
}