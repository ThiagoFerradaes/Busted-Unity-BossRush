using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PontosStatusTexto : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textoDosPontos;

    private void Update() {
        textoDosPontos.text = "Pontos: " + Global.PontosTotaisParaInvestirEmStatus.ToString();
    }
}
