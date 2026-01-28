using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.6f;
    public float gravity = -9.81f;

    [Header("Stamina")]
    public float sprintStaminaCostPerSecond = 20f;

    [Header("Combat")]
    public float combatMoveMultiplier = 0.6f;

    private CharacterController controller;
    private CharacterStats stats;
    private Vector3 velocity;
    private bool isSprinting;
    private bool isInCombat;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        stats = GetComponent<CharacterStats>();
    }

    void Update()
    {
        Move();
        Jump();
        ApplyGravity();
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        isSprinting = Input.GetKey(KeyCode.LeftShift) && z > 0 && stats.currentStamina > 0;

        float speed = isSprinting ? sprintSpeed : walkSpeed;

        if (isInCombat)
            speed *= combatMoveMultiplier;

        if (isSprinting)
            stats.ConsumeStamina(sprintStaminaCostPerSecond * Time.deltaTime);

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);
    }

    void Jump()
    {
        if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void SetCombatState(bool active)
    {
        isInCombat = active;
    }
}
