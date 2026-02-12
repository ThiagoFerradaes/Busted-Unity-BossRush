using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosaoSucata : MonoBehaviour {
    SupremosDescricao fonte;
    void OnEnable() {
        fonte = FindAnyObjectByType<SupremosDescricao>();
    }
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Inimigo")) {
            other.GetComponent<Vida>().ReceberDano(fonte.danoDaSucataQueCaiDoCeu * Global.DanoBase * Global.DanoGeral);
            //fonte.controlerDoJogador.uiCombate.ExibindoDano(fonte.danoDaSucataQueCaiDoCeu * Global.DanoBase * Global.DanoGeral);
        }
    }
}
