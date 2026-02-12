using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombaParedeBones : MonoBehaviour
{
    [HideInInspector] public Bones parent;
    public GameObject explosao;

    private void OnEnable() {
        Transform alvo = FindAnyObjectByType<Controller>().transform;
        
        transform.DOJump(alvo.position,parent.forcaDoPuloDaBombaParede, 1,parent.duracaoDoPuloDaBombaParede).
            OnComplete(() =>
            {
                StartCoroutine(End());
            });
    }

    IEnumerator End() {
        explosao.SetActive(true);
        parent.aManager.TocarSomDoJogo(parent.aManager.somBombaEscudoExplodindo);
        yield return new WaitForSeconds(parent.duracaoDaExplosaoDaBombaParede);
        explosao.SetActive(false);
        parent.aManager.dicionarioSFX[parent.aManager.somBombaEscudoExplodindo].stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        gameObject.SetActive(false);
    }
}
