using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerremotoBullseye : MonoBehaviour
{
    [SerializeField] Bullseye parent;
    [SerializeField] DanoGenerico scriptDoDano;
    private void OnEnable() {
        transform.DOKill();
        scriptDoDano.dano = parent.danoDoTerremoto;
        transform.DOScaleX(parent.quantoCresceAOndaDeTerremoto, parent.tempoPraCrescerAOndaDeTerremoto);
        transform.DOScaleZ(parent.quantoCresceAOndaDeTerremoto, parent.tempoPraCrescerAOndaDeTerremoto).OnComplete(() => End());
    }
    void End() {
        gameObject.SetActive(false);
    }
}
