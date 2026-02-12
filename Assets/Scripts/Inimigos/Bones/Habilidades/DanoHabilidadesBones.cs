using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DanoHabilidadesBones : MonoBehaviour {
    [HideInInspector] public Bones parent;
    [HideInInspector] public float dano;
    bool podeDarDano;

    private void OnEnable() {
        podeDarDano = true;
    }
    private void OnTriggerEnter(Collider other) {
        if (podeDarDano) {
            if (other.gameObject.CompareTag("Player")) {
                if (other.GetComponent<Vida>().possoLevarDano) {
                    podeDarDano = false;
                    other.GetComponent<Vida>().ReceberDano(dano);
                    if (!parent.jogadorCorrompido && other.GetComponent<Vida>().tipoDoObjeto != TipoDeObjetoComVida.Invocacao) {
                        parent.quantiaDeCorrosao++;
                    }
                }
            }
        }
    }
}
