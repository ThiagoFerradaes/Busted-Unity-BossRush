using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PedraBullseye : MonoBehaviour
{
    Bullseye parent;
    [HideInInspector] public Vector3 alvo;
    private void OnEnable() {
        CancelInvoke();
        parent = GameObject.FindAnyObjectByType<Bullseye>();
        Invoke(nameof(End), parent.tempoDoVooDaPedra + 0.1f);

        transform.DOMove(alvo, parent.tempoDoVooDaPedra).SetEase(Ease.Linear);
    }

    void End() {
        transform.DOKill();
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {

            transform.DOKill();

            parent.aManager.TocarSomDoJogo(parent.aManager.somImpactoPedraBullseye);

            transform.position = transform.position;

            gameObject.SetActive(false);
        }
    }
}
