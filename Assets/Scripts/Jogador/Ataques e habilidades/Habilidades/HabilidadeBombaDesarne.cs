using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HabilidadeBombaDesarne : MonoBehaviour
{
    [SerializeField] GameObject explosao;
    [HideInInspector] public float tempoDaExplosao;
    [HideInInspector] public float tamanhoDaExplosao;
    public void Explodir() {
        CancelInvoke();
        explosao.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        explosao.SetActive(true);
        explosao.transform.DOScale(tamanhoDaExplosao, tempoDaExplosao).OnComplete(() =>
        {
            End();
        });
    }

    void End() {
        this.gameObject.SetActive(false);
        explosao.SetActive(false);
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }
}
