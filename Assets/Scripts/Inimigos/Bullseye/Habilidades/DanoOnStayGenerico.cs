using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DanoOnStayGenerico : MonoBehaviour
{
    [HideInInspector] public float dano;
    [HideInInspector] public float tempoEntreOsDanos;
    float tempoPassado = 0;
    private void OnEnable() {
        tempoPassado = 0;
    }

    private void OnTriggerStay(Collider other) {
        if (tempoPassado <= 0) {
            if (other.gameObject.CompareTag("Player")) {
                other.GetComponent<Vida>().ReceberDano(dano);
                tempoPassado = tempoEntreOsDanos;
            }
        }
    }
    private void Update() {
        tempoPassado -= Time.deltaTime;
    }
}
