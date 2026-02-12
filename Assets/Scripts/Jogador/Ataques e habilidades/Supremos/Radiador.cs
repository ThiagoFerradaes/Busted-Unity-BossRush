using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Radiador : MonoBehaviour
{
    public float tempoDeVida;

    private void OnEnable() {
        CancelInvoke();
        Invoke(nameof(End), tempoDeVida);
    }
    void End() {
        transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBounce).OnComplete(()=> gameObject.SetActive(false));  
    }

    public void Destruir() {
        transform.DOKill();
        Destroy(this.gameObject);
    }
}
