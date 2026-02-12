using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuraPosteHabilidade : MonoBehaviour
{
    [SerializeField] PostoDeCuraHabilidade pai;

    private void OnTriggerStay(Collider other) {
        if (other.gameObject.CompareTag("Player")) {
            Vida vidaJogador = other.GetComponent<Vida>();

            if (vidaJogador.vidaAtual < vidaJogador.vidaMaxima) {
                pai.DesligarHitBoxDeCura();
                other.GetComponent<Vida>().CurarVida(pai.fonte.curaDoPoste);
                pai.tempoPassadoEntreAsCuras = pai.fonte.intervaloDasCurasPoste;
            }
        }
    }
}
