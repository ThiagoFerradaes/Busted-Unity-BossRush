using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalaMetralhadoraBones : MonoBehaviour
{
    [HideInInspector] public float velocidadeDaBala;
    [HideInInspector] public float tempoDeVida;

    private void OnEnable() {
        CancelInvoke();
        Invoke(nameof(End), tempoDeVida);
    }
    private void Update() {
        transform.Translate(Time.deltaTime * velocidadeDaBala * Vector3.right);
    }
    void End() {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Player")) {
            End();
        }
    }
}
