using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TiroBonecoTutorial : MonoBehaviour
{
    [SerializeField] float distanciaMaxima;
    [SerializeField] float velocidadeDoTiro;
    [SerializeField] float dano;

    private void OnEnable() {
        float tempoDeVida = distanciaMaxima / velocidadeDoTiro;
        CancelInvoke();
        Invoke(nameof(End), tempoDeVida);
    }
    private void Update() {
        transform.Translate(Time.deltaTime * velocidadeDoTiro * Vector3.forward);
    }
    private void End() {
        gameObject.SetActive(false);
    }
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Player")) {
            other.GetComponent<Vida>().ReceberDano(dano);
            End();
        }
    }
}
