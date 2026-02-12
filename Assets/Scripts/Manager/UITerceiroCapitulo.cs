using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITerceiroCapitulo : UIdeCombate
{
    #region Variaveis
    [Header("Vida Bones")]
    [SerializeField] Image barraDeVidaBones;
    [SerializeField] Vida vidaBones;

    [Header("Vida Bullseye")]
    [SerializeField] Image barraVidaBullseye;
    [SerializeField] Vida vidaBullseye;

    #endregion

    #region Métodos
    public override void Start() {
        base.Start();
    }
    public override void Update() {
        base.Update();
    }
    public override void VidaInimigo() {

        barraDeVidaBones.fillAmount = vidaBones.vidaAtual / vidaBones.vidaMaxima;
        barraVidaBullseye.fillAmount = vidaBullseye.vidaAtual / vidaBullseye.vidaMaxima;
    }

    #endregion
}
