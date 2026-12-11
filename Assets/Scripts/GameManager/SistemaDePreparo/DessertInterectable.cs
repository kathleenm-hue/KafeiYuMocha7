
using UnityEngine;

public class DessertInteractable : MonoBehaviour
{
    [Header("Identificação")]
    public DessertData dessertData;

    [Header("Configuração")]
    public Transform pontoDaSobremesa;

    private bool foiPego = false;

    // Identifica a sobremesa atualmente carregada pelo jogador.
    public static DessertInteractable HeldDessert { get; private set; }

    public DessertData DadosSobremesa => dessertData;

    public bool FoiPego => foiPego;

    public void Interact()
    {
        if (ExpedienteState.Bloqueado || foiPego)
            return;

        if (HeldDessert != null)
        {
            Debug.Log("Você já está segurando uma sobremesa!");
            return;
        }

        if (dessertData == null)
        {
            Debug.LogWarning("Cadastro da sobremesa não configurado!");
            return;
        }

        if (pontoDaSobremesa == null)
        {
            Debug.LogWarning("Pontosobremesa não configurado!");
            return;
        }

        foiPego = true;
        HeldDessert = this;

        transform.SetParent(pontoDaSobremesa);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        Collider[] colliders = GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
            col.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        Debug.Log("Sobremesa pega: " + dessertData.dessertName);
    }

    public void Entregar()
    {
        if (HeldDessert == this)
            HeldDessert = null;

        Debug.Log("Sobremesa entregue: " + dessertData.dessertName);

        Destroy(gameObject);
    }
}
