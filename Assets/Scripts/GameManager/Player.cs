
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    private CharacterController controller;

    [Header("Movimentacao")]
    public float forwardSpeed = 5f;
    public float strafeSpeed = 5f;

    [Header("Gravidade")]
    public float gravity = -9.81f;
    public float groundForce = -2f;
    public float maxFallSpeed = -20f;

    [Header("Controle da Introducao")]
    public bool bloquearControles = false;

    [Header("Agachamento")]
    public KeyCode crouchKey = KeyCode.LeftControl;
    public float crouchHeight = 1f;
    public float crouchSpeed = 8f;

    [Header("Camera e Cabeca")]
    public Transform characterHead;
    public float standingHeadHeight = 1.6f;
    public float crouchingHeadHeight = 1f;

    private float verticalSpeed;
    private float standingHeight;
    private Vector3 standingCenter;

    private bool isCrouching;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        standingHeight = controller.height;
        standingCenter = controller.center;

        controller.minMoveDistance = 0f;
    }

    void Update()
    {
        if (Time.timeScale <= 0f)
            return;

        UpdateCrouch();

        float forwardInput = bloquearControles
            ? 0f
            : Input.GetAxisRaw("Vertical");

        float strafeInput = bloquearControles
            ? 0f
            : Input.GetAxisRaw("Horizontal");

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 movement =
            forward * forwardInput * forwardSpeed +
            right * strafeInput * strafeSpeed;

        if (controller.isGrounded && verticalSpeed < 0f)
        {
            verticalSpeed = -Mathf.Abs(groundForce);
        }
        else
        {
            verticalSpeed += gravity * Time.deltaTime;

            verticalSpeed = Mathf.Max(
                verticalSpeed,
                maxFallSpeed
            );
        }

        movement.y = verticalSpeed;

        CollisionFlags flags = controller.Move(
            movement * Time.deltaTime
        );

        if ((flags & CollisionFlags.Below) != 0)
        {
            verticalSpeed = -Mathf.Abs(groundForce);
        }

        if ((flags & CollisionFlags.Above) != 0 &&
            verticalSpeed > 0f)
        {
            verticalSpeed = 0f;
        }
    }

    void UpdateCrouch()
    {
        isCrouching = Input.GetKey(crouchKey);

        float safeCrouchHeight = Mathf.Max(
            crouchHeight,
            controller.radius * 2f
        );

        float targetHeight = isCrouching
            ? safeCrouchHeight
            : standingHeight;

        float targetCenterY = standingCenter.y -
            (standingHeight - targetHeight) / 2f;

        Vector3 targetCenter = new Vector3(
            standingCenter.x,
            targetCenterY,
            standingCenter.z
        );

        controller.height = Mathf.Lerp(
            controller.height,
            targetHeight,
            crouchSpeed * Time.deltaTime
        );

        controller.center = Vector3.Lerp(
            controller.center,
            targetCenter,
            crouchSpeed * Time.deltaTime
        );

        if (characterHead != null)
        {
            float targetHeadHeight = isCrouching
                ? crouchingHeadHeight
                : standingHeadHeight;

            Vector3 headPosition =
                characterHead.localPosition;

            headPosition.y = Mathf.Lerp(
                headPosition.y,
                targetHeadHeight,
                crouchSpeed * Time.deltaTime
            );

            characterHead.localPosition = headPosition;
        }
    }
}
