using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SupremoTempestadeEletrica : MonoBehaviour
{
    #region Variáveis
    SupremosDescricao fonte;
    Transform transformDoJogador;
    bool podeDarDano = true;
    float tempoPassadoEntreOsDanos;
    float escudoGerado;

    #endregion

    #region Métodos
    private void OnEnable() {
        escudoGerado = 0f;
        fonte = FindAnyObjectByType< SupremosDescricao>();
        transformDoJogador = GameObject.FindGameObjectWithTag("Player").transform;
        Invoke(nameof(End), fonte.tempoDeDuracaoDaAura);
    }
    void Update()
    {
        SeguirJogador();
        ControlandoTempoEntreOsDanos();
    }
    void ControlandoTempoEntreOsDanos() {
        if (tempoPassadoEntreOsDanos <= 0) {
            podeDarDano = true;
        }
        else {
            tempoPassadoEntreOsDanos -= Time.deltaTime;
            podeDarDano = false;
        }
    }
    void End() {
        if (fonte.controlerDoJogador.audio.dicionarioSFX.ContainsKey(fonte.controlerDoJogador.audio.somTempestadeEletrica)) {
            fonte.controlerDoJogador.audio.dicionarioSFX[fonte.controlerDoJogador.audio.somTempestadeEletrica].stop(STOP_MODE.IMMEDIATE);
        }
        fonte.GetComponent<Vida>().TemporizadorDoEscudo(fonte.duracaoEscudoTempestadeEletrica);
        gameObject.SetActive(false);
    }
    void SeguirJogador() {
        transform.position = transformDoJogador.position;
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }
    private void OnTriggerStay(Collider other) {
        if (other.gameObject.CompareTag("Inimigo")){
            if (podeDarDano) {
                other.GetComponent<Vida>().ReceberDano(fonte.danoDaTempestade * Global.DanoBase * Global.DanoGeral);
                //fonte.controlerDoJogador.uiCombate.ExibindoDano(fonte.danoDaTempestade * Global.DanoBase * Global.DanoGeral);
                fonte.GetComponent<Vida>().ReceberEscudo(fonte.escudoGeradoNaTempestade);
                escudoGerado += fonte.escudoGeradoNaTempestade;
                tempoPassadoEntreOsDanos = fonte.intervaloEntreOsDanosDaTempestade;
            }
        }
    }
    #endregion
}
