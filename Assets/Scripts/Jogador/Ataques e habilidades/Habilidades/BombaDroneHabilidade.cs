using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombaDroneHabilidade : MonoBehaviour
{
    [SerializeField] GameObject explosao;
    HabilidadesDescricao fonte;
    [HideInInspector] public int numeroDaBomba;
    private void OnEnable() {
        fonte = FindAnyObjectByType<HabilidadesDescricao>();
        StartCoroutine(Queda());
    }

    IEnumerator Queda() {
        transform.DOMoveY(fonte.alturaDeQuedaDaBombaDrone, fonte.tempoDaQuedaDaBombaDrone).SetEase(Ease.InSine);
        yield return new WaitForSeconds(fonte.tempoDaQuedaDaBombaDrone);
        Explosao();
        yield return new WaitForSeconds(fonte.tempoDaExplosaoDaBombaDrone + 0.1f);
        End();
    }

    void Explosao() {
        explosao.transform.localScale = new Vector3(1, 1, 1);
        explosao.SetActive(true);
        LigarSomExplosao();
        explosao.transform.DOScale(fonte.tamanhoDaExplosaoDaBombaDrone, fonte.tempoDaExplosaoDaBombaDrone).SetEase(Ease.InSine).
            OnComplete(()=> explosao.SetActive(false));
    }
    void LigarSomExplosao() {
        fonte.controllerDoJogador.audio.TocarSomDoJogo(fonte.controllerDoJogador.audio.somDaBombaDroneExplodindo);
    }
    void End() {
        gameObject.SetActive(false);
    }

    public void Destruir() {
        explosao.transform.DOKill();
        Destroy(this.gameObject);
    }
}
