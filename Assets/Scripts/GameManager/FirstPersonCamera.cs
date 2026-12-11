
using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    [Header("Referências")]
    public Transform characterBody;

    [Header("Sensibilidade")]
    public float sensitivityX = 2f;
    public float sensitivityY = 2f;

    [Header("Limites da câmera")]
    public float minVerticalAngle = -60f;
    public float maxVerticalAngle = 60f;

    private float rotationX;
    private float rotationY;

    void Start()
    {
        // Rotação inicial do personagem
        rotationX = characterBody.eulerAngles.y;

        // Rotação inicial vertical da câmera
        rotationY = transform.localEulerAngles.x;

        if (rotationY > 180f)
            rotationY -= 360f;

        rotationY = Mathf.Clamp(
            rotationY,
            minVerticalAngle,
            maxVerticalAngle
        );

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Time.timeScale <= 0f)
            return;

        // Movimento do mouse
        float mouseX = Input.GetAxis("Mouse X") * sensitivityX;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivityY;

        // Rotação horizontal
        rotationX += mouseX;

        // Rotação vertical
        rotationY -= mouseY;

        // Limita a visão vertical
        rotationY = Mathf.Clamp(
            rotationY,
            minVerticalAngle,
            maxVerticalAngle
        );

        // Gira o corpo do jogador para os lados
        characterBody.rotation = Quaternion.Euler(
            0f,
            rotationX,
            0f
        );

        // Gira a câmera para cima e para baixo
        transform.localRotation = Quaternion.Euler(
            rotationY,
            0f,
            0f
        );
    }
}
