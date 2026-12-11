
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIDiaNoite : MonoBehaviour
{
    public DiaManager diaManager;

    public Image imagemPeriodo;
    public TMP_Text textoHorario;

    public Sprite imagemDia;
    public Sprite imagemNoite;

    public float inicioNoite = 17f;

    void LateUpdate()
    {
        if (diaManager == null)
            return;

        bool noite = diaManager.HoraAtual >= inicioNoite;

        if (imagemPeriodo != null)
        {
            Sprite spriteAtual = noite ? imagemNoite : imagemDia;

            if (spriteAtual != null)
                imagemPeriodo.sprite = spriteAtual;

            imagemPeriodo.color = noite
                ? new Color32(40, 54, 79, 255)
                : Color.white;

            // Mantém a cor original quando houver uma arte.
            if (spriteAtual != null)
                imagemPeriodo.color = Color.white;
        }

        if (textoHorario != null)
            textoHorario.text = diaManager.HorarioFormatado;
    }
}
