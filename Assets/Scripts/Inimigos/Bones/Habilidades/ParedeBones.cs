using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParedeBones : MonoBehaviour
{
    [SerializeField] Bones parent;

    private void Update() {
        if (parent.quantiaDeBombasDaParedeAtual < 0) {
            End();
            parent.GetComponent<Vida>().possoLevarDano = true;
        }
    }
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("HabilidadesDoJogador")) {
            parent.quantiaDeBombasDaParedeAtual--;
            if (parent.quantiaDeBombasDaParedeAtual >= 0) {
                parent.SoltarBombaParede();
            }
        }
    }
    public void End() {
        gameObject.SetActive(false);
    }
}
