using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PocaBones : MonoBehaviour {
    [HideInInspector] public Bones parent;
    Controller jogador;
    bool jogadorEmCima;


    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Player")) {
            jogador = other.GetComponent<Controller>();

            if (jogador != null && !jogadorEmCima) {
                jogador.velocidadeDeMovimentoTotal -= parent.desaceleracaoDaPoca;
            }

            jogadorEmCima = true;
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.gameObject.CompareTag("Player")) {

            if (jogador != null) {
                jogador.velocidadeDeMovimentoTotal += parent.desaceleracaoDaPoca;
            }

            jogadorEmCima = false;
            jogador = null;
        }
    }

    private void OnDisable() {
        if (jogadorEmCima && jogador != null) {
            jogador.velocidadeDeMovimentoTotal += parent.desaceleracaoDaPoca;
        }
        jogadorEmCima = false;
        jogador = null;
    }
}
