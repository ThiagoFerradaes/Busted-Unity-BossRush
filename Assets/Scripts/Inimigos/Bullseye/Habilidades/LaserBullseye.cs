using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserBullseye : MonoBehaviour
{
    [SerializeField] DanoOnStayGenerico scriptDano;
    [SerializeField] Bullseye parent;

    private void OnEnable() {
        scriptDano.dano = parent.danoDaInstanciaDoLaser;
        scriptDano.tempoEntreOsDanos = parent.tempoEntreOsDanosDoLaser;
    }
}
