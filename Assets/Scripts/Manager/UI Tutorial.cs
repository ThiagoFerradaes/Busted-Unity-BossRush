using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UITutorial : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textoTipoDeArma;
    [SerializeField] TextMeshProUGUI textoSupremo;
    [SerializeField] TextMeshProUGUI textoHabilidadeUm;
    [SerializeField] TextMeshProUGUI textoHabilidadeDois;

    [SerializeField] TextMeshProUGUI textoVelocidadeDeAtaque;
    [SerializeField] TextMeshProUGUI textoVelocidadeDeMovimento;
    [SerializeField] TextMeshProUGUI textoRecargaDeEnergia;
    [SerializeField] TextMeshProUGUI textoDanoDoDisparo;

    [SerializeField] Controller controllerDoJogador;
    void Update()
    {
        textoTipoDeArma.text = "Tipo de arma: " + Global.ArmaBase;
        textoSupremo.text = "Supremo: " + Global.supremo;
        textoHabilidadeUm.text = "Habilidade Um: " + Global.HabilidadeUm;
        textoHabilidadeDois.text = "Habilidade Dois: " + Global.HabilidadeDois;

        textoVelocidadeDeAtaque.text = "CooldownDoTiro: " + controllerDoJogador.cooldownDoTiroBase.ToString("F1");
        textoVelocidadeDeMovimento.text = "Vel. de Movimento: " + (6 + Global.VelocidadeDeMovimento * Global.VelocidadeDeMovimentoBase);
        textoRecargaDeEnergia.text = "Recarga: " + ((1 + (Global.Recarga * Global.RecargaBase)) * 100) + "%";
        textoDanoDoDisparo.text = "Dano aumentado: " + (1 + (Global.DanoGeral * Global.DanoBase) * 100) + "%";
    }
}
