using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParedeHabilidade : MonoBehaviour
{
    HabilidadesDescricao fonte;
    [HideInInspector] public float vidaMaxima;
    
    private void OnEnable() {
        fonte = FindAnyObjectByType<HabilidadesDescricao>();
        CancelInvoke();
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }
    void End() {
        fonte.controllerDoJogador.audio.TocarSomDoJogo(fonte.controllerDoJogador.audio.somDaParedeQuebrando);
        fonte.ResetarCooldownParede();
        gameObject.SetActive(false);
    }
    private void OnDisable() {
        End();
    }
}
