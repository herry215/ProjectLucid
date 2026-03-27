using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    public bool isDashing = false;
    private float dashTimeLeft;
    private float lastDashTime;
    private Vector2 dashDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isDashing) return;

        moveInput.x = Keyboard.current.dKey.isPressed ? 1f :
                      Keyboard.current.aKey.isPressed ? -1f : 0f;
        moveInput.y = Keyboard.current.wKey.isPressed ? 1f :
                      Keyboard.current.sKey.isPressed ? -1f : 0f;
        moveInput = moveInput.normalized;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // 스킬 보너스 적용
            float totalCooldown = dashCooldown;
            if (SkillManager.instance != null)
                totalCooldown -= SkillManager.instance.dashCooldownBonus;

            if (Time.time >= lastDashTime + totalCooldown)
            {
                StartDash();
            }
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            dashTimeLeft -= Time.fixedDeltaTime;
            if (dashTimeLeft <= 0)
                isDashing = false;
            return;
        }

        // 스킬 보너스 적용
        float totalSpeed = moveSpeed;
        if (SkillManager.instance != null)
            totalSpeed += SkillManager.instance.speedBonus;
        //Debug.Log("현재 이동속도: " + totalSpeed); // ← 추가

        rb.linearVelocity = moveInput * totalSpeed;
    }

    void StartDash()
    {
        isDashing = true;
        dashTimeLeft = dashDuration;
        lastDashTime = Time.time;
        dashDirection = moveInput != Vector2.zero ? moveInput : Vector2.up;
        rb.linearVelocity = dashDirection * dashSpeed;
    }
}