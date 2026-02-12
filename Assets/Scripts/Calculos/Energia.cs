using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Energia : MonoBehaviour
{
    [SerializeField] SupremosDescricao infoSupremo;

    private void Update() {
        ControleDeEnergia();
    }
    void ControleDeEnergia() {
        if (Global.energia >= infoSupremo.custoDeEnergiaDoSupremo) {
            Global.energia = infoSupremo.custoDeEnergiaDoSupremo;
        }
    }
    public void RecuperarEnergia(float energia) {
        Global.energia += (energia * (1 + (Global.Recarga * Global.RecargaBase)));
    }
}
