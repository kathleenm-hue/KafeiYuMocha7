using UnityEngine;


[RequireComponent(typeof(CharacterController))]
public class MeilinPl : MonoBehaviour
{
    private CharacterController controller;
    private Camera mainCamera;


    [Header("Movimentacao")]
    public float forwardSpeed = 5f;
    public float strafeSpeed = 5f;


    [Header("Gravidade")]
    public float gravity = 0f;


    [Header("Agachamento")]
    public KeyCode crouchKey = KeyCode.C;
    public float crouchSpeedMultiplier = 0.5f;
    public float crouchCameraOffset = 0.5f;
    public float crouchTransitionSpeed = 6f;


    public Transform cameraPivot;


    [Header("Controle da Introducao")]
    public bool bloquearControles = false;


    [Header("Interacao (Raycast)")]
    public float interactDistance = 3f;
    public KeyCode interactKey = KeyCode.E;


    private float verticalSpeed;
    private float alturaOriginalCamera;
    private bool isCrouching;


    public bool IsCrouching => isCrouching;


    void Awake()
    {
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }


    void Start()
    {
        if (cameraPivot != null)
        {
            alturaOriginalCamera =
                cameraPivot.localPosition.y;
        }
    }


    void Update()
    {
        if (Time.timeScale <= 0f)
            return;


        // Agachamento
        isCrouching =
            !bloquearControles &&
            Input.GetKey(crouchKey);



        // Movimentacao
        float forwardInput = bloquearControles
            ? 0f
            : Input.GetAxisRaw("Vertical");


        float strafeInput = bloquearControles
            ? 0f
            : Input.GetAxisRaw("Horizontal");


        float multiplicador = isCrouching
            ? crouchSpeedMultiplier
            : 1f;


        Vector3 forward =
            forwardInput *
            forwardSpeed *
            multiplicador *
            transform.forward;


        Vector3 strafe =
            strafeInput *
            strafeSpeed *
            multiplicador *
            transform.right;


        // Gravidade
        if (gravity != 0f)
        {
            if (controller.isGrounded &&
                verticalSpeed < 0f)
            {
                verticalSpeed = -2f;
            }


            verticalSpeed += gravity * Time.deltaTime;
        }
        else
        {
            verticalSpeed = 0f;
        }


        Vector3 vertical =
            Vector3.up * verticalSpeed;


        Vector3 finalVelocity =
            forward + strafe + vertical;


        CollisionFlags flags = controller.Move(
            finalVelocity * Time.deltaTime
        );


        if ((flags & CollisionFlags.Below) != 0 &&
            verticalSpeed < 0f)
        {
            verticalSpeed = -2f;
        }
    }


    void LateUpdate()
    {
        if (cameraPivot == null ||
            Time.timeScale <= 0f)
            return;


        AtualizarCamera();
    }


    void AtualizarCamera()
    {
        float alturaAlvo = isCrouching
            ? alturaOriginalCamera - crouchCameraOffset
            : alturaOriginalCamera;


        Vector3 posicao =
            cameraPivot.localPosition;


        posicao.y = Mathf.MoveTowards(
            posicao.y,
            alturaAlvo,
            crouchTransitionSpeed * Time.deltaTime
        );


        cameraPivot.localPosition = posicao;
    }



}