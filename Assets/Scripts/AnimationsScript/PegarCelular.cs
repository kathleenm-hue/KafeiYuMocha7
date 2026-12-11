
using UnityEngine;
using TMPro;
using System.Collections;

public class PegarCelular : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Camera cameraJogador;
    [SerializeField] private Transform pontoSegurar;
    [SerializeField] private GameObject celular;

    [Header("Interação")]
    [SerializeField] private float distanciaInteracao = 3f;
    [SerializeField] private TMP_Text mensagemInteracao;
    [SerializeField] private float duracaoPegar = 0.6f;
    [SerializeField] private float duracaoDevolver = 0.6f;

    [Header("Ligação")]
    [SerializeField] private AudioSource toqueCelular;
    [SerializeField] private GameObject telaLigacao;
    [SerializeField] private DialogoChefe dialogoChefe;

    private Transform paiOriginal;
    private Vector3 posicaoLocalOriginal;
    private Quaternion rotacaoLocalOriginal;
    private Vector3 escalaLocalOriginal;
    private Vector3 posicaoMundoOriginal;
    private Quaternion rotacaoMundoOriginal;

    private Rigidbody fisica;
    private bool eraCinematico;
    private bool usavaGravidade;
    private Collider[] colliders;
    private bool[] collidersAtivos;

    private bool celularPegado;
    private bool emAnimacao;
    private bool jaDevolvido;

    private void Start()
    {
        if (cameraJogador == null)
            cameraJogador = Camera.main;

        if (celular == null)
        {
            Debug.LogError(
                "PegarCelular: arraste o objeto do celular para o campo correspondente no Inspector."
            );
            return;
        }

        Transform t = celular.transform;

        paiOriginal = t.parent;
        posicaoLocalOriginal = t.localPosition;
        rotacaoLocalOriginal = t.localRotation;
        escalaLocalOriginal = t.localScale;
        posicaoMundoOriginal = t.position;
        rotacaoMundoOriginal = t.rotation;

        fisica = celular.GetComponent<Rigidbody>();

        if (fisica != null)
        {
            eraCinematico = fisica.isKinematic;
            usavaGravidade = fisica.useGravity;
        }

        colliders = celular.GetComponentsInChildren<Collider>(true);
        collidersAtivos = new bool[colliders.Length];

        for (int i = 0; i < colliders.Length; i++)
        {
            collidersAtivos[i] = colliders[i].enabled;
        }

        if (telaLigacao != null)
            telaLigacao.SetActive(false);

        if (mensagemInteracao != null)
            mensagemInteracao.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (celularPegado || emAnimacao || jaDevolvido ||
            cameraJogador == null || celular == null)
            return;

        Ray raio = new Ray(
            cameraJogador.transform.position,
            cameraJogador.transform.forward
        );

        bool olhando = false;

        if (Physics.Raycast(
            raio,
            out RaycastHit acerto,
            distanciaInteracao))
        {
            Transform atingido = acerto.collider.transform;

            olhando = atingido == celular.transform ||
                      atingido.IsChildOf(celular.transform);
        }

        if (mensagemInteracao != null)
        {
            mensagemInteracao.gameObject.SetActive(olhando);

            if (olhando)
            {
                mensagemInteracao.text =
                    "Aperte E para pegar o celular.";
            }
        }

        if (olhando && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(PegarCelularDaMesa());
        }
    }

    private IEnumerator PegarCelularDaMesa()
    {
        if (celular == null || pontoSegurar == null)
        {
            Debug.LogError(
                "PegarCelular: faltam as referências do celular ou do ponto de segurar."
            );
            yield break;
        }

        emAnimacao = true;

        if (mensagemInteracao != null)
            mensagemInteracao.gameObject.SetActive(false);

        if (fisica != null)
        {
            fisica.isKinematic = true;
            fisica.useGravity = false;
        }

        foreach (Collider col in colliders)
        {
            if (col != null)
                col.enabled = false;
        }

        Transform t = celular.transform;

        Vector3 inicio = t.position;
        Quaternion rotInicio = t.rotation;

        t.SetParent(null, true);

        float tempo = 0f;
        float duracao = Mathf.Max(0.01f, duracaoPegar);

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;

            float p = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01(tempo / duracao)
            );

            t.position = Vector3.Lerp(
                inicio,
                pontoSegurar.position,
                p
            );

            t.rotation = Quaternion.Slerp(
                rotInicio,
                pontoSegurar.rotation,
                p
            );

            yield return null;
        }

        t.SetParent(pontoSegurar, true);
        t.localPosition = Vector3.zero;
        t.localRotation = Quaternion.identity;

        celularPegado = true;
        emAnimacao = false;

        if (toqueCelular != null)
            toqueCelular.Stop();

        if (telaLigacao != null)
            telaLigacao.SetActive(true);

        if (dialogoChefe != null)
        {
            dialogoChefe.IniciarDialogo();
        }
        else
        {
            Debug.LogError(
                "PegarCelular: associe o componente DialogoChefe no Inspector."
            );
        }
    }

    public IEnumerator DevolverCelular()
    {
        if (celular == null || !celularPegado || emAnimacao)
            yield break;

        emAnimacao = true;

        if (telaLigacao != null)
            telaLigacao.SetActive(false);

        Transform t = celular.transform;

        Vector3 inicio = t.position;
        Quaternion rotInicio = t.rotation;

        t.SetParent(null, true);

        float tempo = 0f;
        float duracao = Mathf.Max(0.01f, duracaoDevolver);

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;

            float p = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01(tempo / duracao)
            );

            Vector3 destino = paiOriginal != null
                ? paiOriginal.TransformPoint(posicaoLocalOriginal)
                : posicaoMundoOriginal;

            Quaternion rotDestino = paiOriginal != null
                ? paiOriginal.rotation * rotacaoLocalOriginal
                : rotacaoMundoOriginal;

            t.position = Vector3.Lerp(
                inicio,
                destino,
                p
            );

            t.rotation = Quaternion.Slerp(
                rotInicio,
                rotDestino,
                p
            );

            yield return null;
        }

        t.SetParent(paiOriginal, true);

        if (paiOriginal != null)
        {
            t.localPosition = posicaoLocalOriginal;
            t.localRotation = rotacaoLocalOriginal;
        }
        else
        {
            t.position = posicaoMundoOriginal;
            t.rotation = rotacaoMundoOriginal;
        }

        t.localScale = escalaLocalOriginal;

        if (fisica != null)
        {
            fisica.isKinematic = eraCinematico;
            fisica.useGravity = usavaGravidade;
        }

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] != null)
                colliders[i].enabled = collidersAtivos[i];
        }

        celularPegado = false;
        jaDevolvido = true;
        emAnimacao = false;

        Debug.Log("Celular devolvido à mesa.");
    }
}
