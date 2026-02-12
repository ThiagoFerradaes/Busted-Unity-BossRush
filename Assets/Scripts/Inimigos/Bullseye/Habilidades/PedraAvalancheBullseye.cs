using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PedraAvalancheBullseye : MonoBehaviour
{
    [HideInInspector] public Bullseye parent;
    Coroutine corrotina;
    [SerializeField] GameObject explosao;
    [SerializeField] GameObject particulaDaExplosao;
    private void OnEnable() {
        explosao.SetActive(false);
        particulaDaExplosao.SetActive(false);
        explosao.GetComponent<DanoGenerico>().dano = parent.danoDaPedraAvalanche;
        transform.DOScale(new Vector3(6, 6, 6), 1).OnComplete(() =>
        {
            transform.DOMoveY(2, parent.tempoParaCadaPedraCair).SetEase(Ease.InSine).OnComplete(() =>
            {
                corrotina = StartCoroutine(Explodir());
            });
        });

    }

    IEnumerator Explodir() {
        explosao.SetActive(true);
        particulaDaExplosao.SetActive(true);
        parent.aManager.TocarSomDoJogo(parent.aManager.somImpactoAvalanche);
        yield return new WaitForSeconds(parent.duracaoDaExplosaoDaPedraAvalanche);
        explosao.SetActive(false);
        particulaDaExplosao.SetActive(false);
        End();
    }
    void End() {
        particulaDaExplosao.SetActive(true);
        explosao.SetActive(false);
        gameObject.SetActive(false);
    }
}
