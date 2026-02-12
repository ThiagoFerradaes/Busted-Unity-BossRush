using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E_Bom_Desa_Habilidade : MonoBehaviour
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
                fonte.controllerDoJogador.energia.RecuperarEnergia(fonte.energiaGeradaDesarme);
                other.GetComponent<Vida>().ReceberDano(fonte.danoDoDesarme * Global.DanoBase * Global.DanoGeral);
                podeGerarEnergia = false;
            }
            else return;
        }
    }
}
