using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sucata : MonoBehaviour
{
    #region Variáveis
    [SerializeField] float posicaoXOffSett;
    [SerializeField] float posicaoYOffSett;
    [SerializeField] float tempoDaQueda;
    [SerializeField] GameObject explosao;
    SupremosDescricao fonte;
    #endregion

    #region Métodos
    private void OnEnable() {
        fonte = FindAnyObjectByType<SupremosDescricao>();
        transform.DOKill();
        transform.DOMoveX(transform.position.x + posicaoXOffSett, tempoDaQueda);
        transform.DOMoveY(transform.position.y + posicaoYOffSett, tempoDaQueda);
        fonte.controlerDoJogador.audio.TocarSomDoJogo(fonte.controlerDoJogador.audio.somDeAlgoCaindo);
        CancelInvoke();
    }
    void End() {
        explosao.SetActive(false);
        transform.DOKill();
        gameObject.SetActive(false);
    }
    public void Destruir() {
        Destroy(this.gameObject);
        transform.DOKill();
    }
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Chao")) {
            explosao.SetActive(true);
            fonte.controlerDoJogador.audio.TocarSomDoJogo(fonte.controlerDoJogador.audio.somDoImpactoDaSucata);
            Invoke(nameof(End), fonte.tempoDaExplosaoSucata);
        }
    }
    #endregion
}
