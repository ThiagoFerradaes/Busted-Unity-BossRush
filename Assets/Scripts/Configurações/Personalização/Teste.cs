using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Teste : MonoBehaviour
{
    [SerializeField] bool um;
    [SerializeField] bool supremo;
    [SerializeField] TextMeshProUGUI texto;

    private void Update() {
        if (um) {
            switch (Global.HabilidadeUm) {
                case HabilidadesBasicas.Boomerang:
                    texto.text = "Habilidade um: Chapéu Boomerang";
                    break;
                case HabilidadesBasicas.Tachinhas:
                    texto.text = "Habilidade um: Tachinhas";
                    break;
                case HabilidadesBasicas.Bomba_Eletrica:
                    texto.text = "Habilidade um: Bomba Elétrica";
                    break;
                case HabilidadesBasicas.Drone:
                    texto.text = "Habilidade um: Drone";
                    break;
                case HabilidadesBasicas.Boost:
                    texto.text = "Habilidade um: Boost";
                    break;
                case HabilidadesBasicas.Distancia_Aumentada:
                    texto.text = "Habilidade um: Aumento da distância";
                    break;
                case HabilidadesBasicas.PostoDeCura:
                    texto.text = "Habilidade um: Poste de cura";
                    break;
                case HabilidadesBasicas.Escudo:
                    texto.text = "Habilidade um: Escudo";
                    break;
                case HabilidadesBasicas.ConstrucaoDeParede:
                    texto.text = "Habilidade um: Parede Protetora";
                    break;
            }
        }
        else if(!um) {
            texto.text = "Habilidade dois: " + Global.HabilidadeDois.ToString();
            switch (Global.HabilidadeDois) {
                case HabilidadesBasicas.Boomerang:
                    texto.text = "Habilidade dois: Chapéu Boomerang";
                    break;
                case HabilidadesBasicas.Tachinhas:
                    texto.text = "Habilidade dois: Tachinhas";
                    break;
                case HabilidadesBasicas.Bomba_Eletrica:
                    texto.text = "Habilidade dois: Bomba Elétrica";
                    break;
                case HabilidadesBasicas.Drone:
                    texto.text = "Habilidade dois: Drone";
                    break;
                case HabilidadesBasicas.Boost:
                    texto.text = "Habilidade dois: Boost";
                    break;
                case HabilidadesBasicas.Distancia_Aumentada:
                    texto.text = "Habilidade dois: Aumento da distância";
                    break;
                case HabilidadesBasicas.PostoDeCura:
                    texto.text = "Habilidade dois: Poste de cura";
                    break;
                case HabilidadesBasicas.Escudo:
                    texto.text = "Habilidade dois: Escudo";
                    break;
                case HabilidadesBasicas.ConstrucaoDeParede:
                    texto.text = "Habilidade dois: Parede Protetora";
                    break;
            }
        }
        if (supremo) {
            switch(Global.supremo) {
                case(Supremos.Foguete):
                    texto.text = "Dispara um foguete super rápido em linha reta, causa uma explosão com muito dano.";
                    break;
                case (Supremos.RoboAuxiliar):
                    texto.text = "Ativa um robô que te ajuda na batalha arremessando bônus de cura e disparando contra os inimigos.";
                    break;
                case (Supremos.TiroMetralhadora):
                    texto.text = "Dispara rapidamente uma grande sequencia de tiros para frente, é possível se movimentar enquanto dispara.";
                    break;
                case (Supremos.ChuvaDeSucata):
                    texto.text = "Inicia um ataque aéreo que lança partes de robôs sucateados pelo campo de batalha," +
                        " cada sucata causa grande dano, se acertarem.";
                    break;
                case (Supremos.CalorDeMatar):
                    texto.text = "Ativa radiadores no campo de batalha, o calor emitido enfraquece o metal fazendo com que todos os robôs" +
                        " recebam mais dano, além disso XR-1F recebe um grande aumento na velocidade de disparo.";
                    break;
                case (Supremos.TempestadeEletrica):
                    texto.text = "Ativa uma tempestade elétrica ao redor do XR-1F, os raios causam dano nos inimigos e concede defesa em forma de escudo.";
                    break;
            }
        }
    }
}

