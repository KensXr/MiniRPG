using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float sprintSpeed = 9f;
    [SerializeField] private float rotationSpeed = 10f;

    private float verticalVelocity;

    private CharacterController controller;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private Animator animator;
    private InputAction attackAction;
    private InputAction specialAttackAction;
    private Health health;
    private bool inputEnabled=true;



    void Start()
    {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        Cursor.lockState = CursorLockMode.Locked;

        animator = GetComponentInChildren<Animator>();

        attackAction = InputSystem.actions.FindAction("Attack");
        specialAttackAction = InputSystem.actions.FindAction("SpecialAttack");

        health = GetComponent<Health>();
        health.OnHit += HandleHit;
        health.OnDeath += HandleDeath;


    }

    void Update()
    {

        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        Vector2 input = inputEnabled ? moveAction.ReadValue<Vector2>() : Vector2.zero;

        // 2. Convertirlo a una dirección en el suelo (X y Z)
        float currentSpeed;
        if (sprintAction.IsPressed() && controller.isGrounded)
        {
            currentSpeed = sprintSpeed;
        }
        else
        {
            currentSpeed = speed;
        }

        

        // Ejes de la cámara, aplanados sobre el suelo
        Transform cam = Camera.main.transform;
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        // Dirección según las teclas y la cámara
        Vector3 direction = camForward * input.y + camRight * input.x;
        Vector3 move = direction * currentSpeed;

        bool isAttacking = animator.GetCurrentAnimatorStateInfo(0).IsName("Attack");
        bool isSpecialAttack = animator.GetCurrentAnimatorStateInfo(0).IsName("SpecialAttack");
        bool isHit = animator.GetCurrentAnimatorStateInfo(0).IsName("Hit");
        if (isAttacking || isSpecialAttack || isHit)
        {
            move = Vector3.zero;
        }

        if (direction.magnitude > 0.1f && !isAttacking && !isSpecialAttack && !isHit)   // tampoco gira mientras ataca
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        } 

        if (jumpAction.WasPressedThisFrame() && controller.isGrounded && inputEnabled)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        verticalVelocity += gravity * Time.deltaTime;

        // 3. Mover al personaje
        animator.SetFloat("Speed", move.magnitude, 0.1f, Time.deltaTime);
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);
        animator.SetBool("IsGrounded", controller.isGrounded);

        if (attackAction.WasPressedThisFrame() && controller.isGrounded && inputEnabled && !isHit && !isAttacking && !isSpecialAttack)
        {
            animator.SetTrigger("Attack");
        }else if (specialAttackAction.WasPressedThisFrame() && controller.isGrounded && inputEnabled && !isHit && !isAttacking && !isSpecialAttack)
        {
            animator.SetTrigger("SpecialAttack");
        }
    }

    private void HandleHit()
    {
        bool isAttacking = animator.GetCurrentAnimatorStateInfo(0).IsName("Attack");
        bool isSpecialAttack = animator.GetCurrentAnimatorStateInfo(0).IsName("SpecialAttack");
        if(isAttacking || isSpecialAttack) return;
        animator.SetTrigger("Hit");            // reproducir la animación Hit
        
    }

    private void HandleDeath()
    {
        animator.SetTrigger("Die");            // reproducir la animación Die
        enabled = false;                     // apagar este script
    }

    public void SetInputEnabled(bool value)
    {
        inputEnabled=value;
    }
}