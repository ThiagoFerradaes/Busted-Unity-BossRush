using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosaoBombaDroneHabilidade : MonoBehaviour
{
    HabilidadesDescricao fonte;
    bool podeGerarEnergia = true;

    private void OnEnable() {
        fonte = FindAnyObjectByType<HabilidadesDescricao>();
        podeGerarEnergia = true;
    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Inimigo")) {
            if (podeGerarEnergia) {
                fonte.controllerDoJogador.energia.RecuperarEnergia(fonte.energiaRecuperadaBombaDrone);
                other.GetComponent<Vida>().ReceberDano(fonte.danoDaExplosaoBombaDrone * Global.DanoBase * Global.DanoGeral);
                podeGerarEnergia = false;
                //fonte.controllerDoJogador.uiCombate.ExibindoDano(fonte.danoDaExplosaoBombaDrone * Global.DanoBase * Global.DanoGeral);
            }
            else return;
        }
    }
}
