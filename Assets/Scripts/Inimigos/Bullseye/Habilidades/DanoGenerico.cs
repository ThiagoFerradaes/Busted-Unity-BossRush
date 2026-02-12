using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DanoGenerico : MonoBehaviour
{
    [HideInInspector] public float dano;
    bool podeDarDano = true;
    private void OnEnable() {
        podeDarDano = true;
    }
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Player") && podeDarDano) {
            podeDarDano = false;
            other.GetComponent<Vida>().ReceberDano(dano);
        }
    }
}
