
using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    [Header("Interacao")]
    public KeyCode interactKey = KeyCode.E;
    public float interactDistance = 2f;
    public Camera playerCamera;
    public Transform player;

    [Header("Pivos das portas")]
    public Transform doorPivot1;
    public Transform doorPivot2;

    [Header("Colliders das portas")]
    public Collider doorCollider1;
    public Collider doorCollider2;

    [Header("Configuracoes da abertura")]
    public float openAngle = 90f;
    public float openAngle2 = -90f;
    public float openSpeed = 120f;

    [Header("Diagnostico")]
    public bool modoTeste = false;

    private bool isOpen;

    private Quaternion closed1;
    private Quaternion closed2;

    private Quaternion opened1;
    private Quaternion opened2;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (doorPivot1 == null || doorPivot2 == null)
        {
            Debug.LogError("Os dois pivos precisam ser configurados!");
            enabled = false;
            return;
        }

        if (player == null)
        {
            Debug.LogError("Player nao foi configurado!");
            enabled = false;
            return;
        }

        closed1 = doorPivot1.localRotation;
        closed2 = doorPivot2.localRotation;

        opened1 = closed1 *
            Quaternion.Euler(0f, openAngle, 0f);

        opened2 = closed2 *
            Quaternion.Euler(0f, openAngle2, 0f);
    }

    void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            if (modoTeste)
            {
                // Mesmo no modo teste, exige proximidade
                if (IsPlayerNearDoor())
                    ToggleDoor();
            }
            else
            {
                CheckInteraction();
            }
        }

        doorPivot1.localRotation =
            Quaternion.RotateTowards(
                doorPivot1.localRotation,
                isOpen ? opened1 : closed1,
                openSpeed * Time.deltaTime
            );

        doorPivot2.localRotation =
            Quaternion.RotateTowards(
                doorPivot2.localRotation,
                isOpen ? opened2 : closed2,
                openSpeed * Time.deltaTime
            );
    }

    bool IsPlayerNearDoor()
    {
        if (player == null)
            return false;

        Vector3 playerPosition =
            player.position + Vector3.up;

        float distance1 = doorCollider1 != null
            ? Vector3.Distance(
                playerPosition,
                doorCollider1.ClosestPoint(playerPosition))
            : Vector3.Distance(playerPosition, doorPivot1.position);

        float distance2 = doorCollider2 != null
            ? Vector3.Distance(
                playerPosition,
                doorCollider2.ClosestPoint(playerPosition))
            : Vector3.Distance(playerPosition, doorPivot2.position);

        return Mathf.Min(distance1, distance2) <= interactDistance;
    }

    void CheckInteraction()
    {
        if (playerCamera == null)
            return;

        // Primeiro verifica a proximidade
        if (!IsPlayerNearDoor())
            return;

        // Depois verifica para onde o jogador esta olhando
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactDistance
        ))
        {
            bool atingiuPorta1 =
                doorCollider1 != null &&
                hit.collider == doorCollider1;

            bool atingiuPorta2 =
                doorCollider2 != null &&
                hit.collider == doorCollider2;

            if (atingiuPorta1 || atingiuPorta2)
                ToggleDoor();
        }
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;

        Debug.Log(isOpen
            ? "Abrindo porta dupla!"
            : "Fechando porta dupla!");
    }
}
