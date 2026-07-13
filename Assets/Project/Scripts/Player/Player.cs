using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class Player : MonoBehaviour
{
    public float moveSpeed;
    public float maxMoveSpeed;
    public float rotationSpeed;
    private bool isJumping = false;
    public bool isPaused;
    public float jumpForce = 8f;
    public float gravity = -20f;
    private float velocityY;
    private Transform myCam;
    CharacterController controller;
    Animator animator;
    PlayerCombat playerCombat;
    public Animator Animator { get => animator; set => animator = value; }
    public bool IsLocalPlayer { get; private set; }
    public static Player LocalInstance { get; private set; }
    public Vitals Vitals { get; private set; }

    void Awake()
    {
        Vitals = GetComponent<Vitals>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsLocalPlayer = true;
        if (IsLocalPlayer)
        {
            LocalInstance = this;
            controller = GetComponent<CharacterController>();
            playerCombat = GetComponent<PlayerCombat>();
            if (Animator == null) Animator = GetComponent<Animator>();
            myCam = Camera.main.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsLocalPlayer) return; // garante que apenas o jogador local processa a entrada

        Paused(); // aplica o estado de pausa primeiro

        if (isPaused)
        {
            animator.SetBool("Move", false);
            return; // sai do Update sem chamar Move() nem Jump()
        }

        Move();

        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard[InputManager.Instance.jump].wasPressedThisFrame && !isJumping)
        {
            Jump();
        }
    }

    void Paused()
    {
        // Do not change Time.timeScale here — that pauses the whole scene.
        // Instead, disable the CharacterController so only the player stops moving.
        if (controller != null)
        {
            controller.enabled = !isPaused;
        }
    }

    void Move()
    {
        if (controller == null || !controller.enabled) return;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        animator.SetBool("Grounded", controller.isGrounded);

        bool isAttacking = playerCombat != null && playerCombat.IsAttacking;

        float horizontal = 0f;
        float vertical = 0f;

        if (!isAttacking)
        {
            if (keyboard[InputManager.Instance.moveRight].isPressed) horizontal += 1f;
            if (keyboard[InputManager.Instance.moveLeft].isPressed) horizontal -= 1f;
            if (keyboard[InputManager.Instance.moveUp].isPressed) vertical += 1f;
            if (keyboard[InputManager.Instance.moveDown].isPressed) vertical -= 1f;
        }

        Vector3 movimento = new Vector3(horizontal, 0, vertical).normalized;
        movimento = myCam.TransformDirection(movimento);
        movimento.y = 0f;

        if (controller.isGrounded && velocityY < 0)
        {
            velocityY = -2f;
        }
        else
        {
            velocityY += gravity * Time.deltaTime;
        }

        Vector3 finalMove = isAttacking ? Vector3.zero : movimento * moveSpeed;
        finalMove.y = velocityY;

        controller.Move(finalMove * Time.deltaTime);

        if (!isAttacking && movimento != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movimento), rotationSpeed * Time.deltaTime);
        }

        animator.SetBool("Move", !isAttacking && movimento != Vector3.zero);
    }

    public void Jump()
    {
        if (isJumping || isPaused || !controller.isGrounded) return;
        if (playerCombat != null && playerCombat.IsAttacking) return;
        isJumping = true;
        velocityY = jumpForce;
        Animator.SetTrigger("Jump");
        StartCoroutine(JumpCollectRoutine());
    }

    IEnumerator JumpCollectRoutine()
    {
        float elapsed = 0f;
        float duration = 0.7f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        isJumping = false;
    }
}
