using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PedraLinhaDePerigoBones : MonoBehaviour
{
    [HideInInspector] public Bones parent;

    private void OnEnable() {
        transform.DOKill();
        transform.DOScale(parent.scaleDoObjetoLinha, parent.tempoDeVidaDoObjetoLinha).OnComplete(()=> End());
    }
    private void Update() {
        transform.Translate(Time.deltaTime * parent.velocidadeDoObjetoLinha * Vector3.right);
    }
    void End() {
        gameObject.SetActive(false);
    }
}
