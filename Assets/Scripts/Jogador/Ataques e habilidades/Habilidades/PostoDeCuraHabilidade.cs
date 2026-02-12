using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PostoDeCuraHabilidade : MonoBehaviour {

    // Objetos filhos
    [SerializeField] GameObject particula;
    [SerializeField] GameObject hitBoxDeCura;

    // Atributos
    [HideInInspector] public HabilidadesDescricao fonte;
    [HideInInspector] public bool ligueOEfeitoDeCura;
    [HideInInspector] public float tempoPassadoEntreAsCuras;
    [HideInInspector] public bool podeCurar = true;

    private void OnEnable() {
        fonte = FindAnyObjectByType<HabilidadesDescricao>();

        // Resetando atributos
        transform.localScale = Vector3.one;
        ligueOEfeitoDeCura = false;
        tempoPassadoEntreAsCuras = 2;
        DesligarHitBoxDeCura();

    }

    void Update() {
        TempoPassadoEntreAsCuras();
    }
    void TempoPassadoEntreAsCuras() {
        if (tempoPassadoEntreAsCuras <= 0) {
            tempoPassadoEntreAsCuras = 0;
            if (podeCurar) {
                LigarHitBoxDeCura();
            }
        }
        else {
            tempoPassadoEntreAsCuras -= Time.deltaTime;
        }
    }
    void LigarHitBoxDeCura() {
        hitBoxDeCura.SetActive(true);
        particula.SetActive(true);
        podeCurar = false;
    }
    public void DesligarHitBoxDeCura() {
        hitBoxDeCura.SetActive(false );
        particula.SetActive(false);
        podeCurar = true;
    }
    public void Destruir() {
        Destroy(this.gameObject);
    }

    private void OnDisable() {
        DesligarHitBoxDeCura();
        fonte.StopCoroutine(nameof(fonte.TempoDeVidaPostoDeCura));
        fonte.ResetarCooldownPosto();
    }
}
