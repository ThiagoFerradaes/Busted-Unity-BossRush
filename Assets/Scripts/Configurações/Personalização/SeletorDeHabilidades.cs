using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SeletorDeHabilidades : MonoBehaviour {
    #region Variáveis
    [SerializeField] bool fileiraUm;
    [SerializeField] bool fileiraDois;
    [SerializeField] Image[] habilidades;
    [SerializeField] Sprite[] habilidadeUmSelecionada;
    [SerializeField] Sprite[] habilidadeUmNaoSelecionada;
    [SerializeField] Sprite[] habilidadeDoisSelecionada;
    [SerializeField] Sprite[] habilidadeDoisNaoSelecionada;
    #endregion

    #region Métodos
    private void Update() {
        if (Global.HabilidadeUm == Global.HabilidadeDois) {
            if (Global.cliqueUm) {
                if (Global.HabilidadeDois != HabilidadesBasicas.Boomerang) {
                    Global.HabilidadeDois = HabilidadesBasicas.Boomerang;
                }
                else {
                    Global.HabilidadeDois = HabilidadesBasicas.Tachinhas;
                }
            }
            else {
                if (Global.HabilidadeUm != HabilidadesBasicas.Boomerang) {
                    Global.HabilidadeUm = HabilidadesBasicas.Boomerang;
                }
                else {
                    Global.HabilidadeUm = HabilidadesBasicas.Tachinhas;
                }
            }
        }
        MudancaDeCor();
    }
    private void MudancaDeCor() {
        if (fileiraUm) {
            switch (Global.HabilidadeUm) {
                case HabilidadesBasicas.Boomerang: {
                        for (int i =0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeUmNaoSelecionada[i];
                        }
                        habilidades[0].sprite = habilidadeUmSelecionada[0];
                        break;
                    }
                case HabilidadesBasicas.Bomba_Eletrica: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeUmNaoSelecionada[i];
                        }
                        habilidades[1].sprite = habilidadeUmSelecionada[1];
                        break;
                    }
                case HabilidadesBasicas.Tachinhas: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeUmNaoSelecionada[i];
                        }
                        habilidades[2].sprite = habilidadeUmSelecionada[2];
                        break;
                    }
                case HabilidadesBasicas.Boost: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeUmNaoSelecionada[i];
                        }
                        habilidades[3].sprite = habilidadeUmSelecionada[3];
                        break;
                    }
                case HabilidadesBasicas.Drone: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeUmNaoSelecionada[i];
                        }
                        habilidades[4].sprite = habilidadeUmSelecionada[4];
                        break;
                    }
                case HabilidadesBasicas.Distancia_Aumentada: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeUmNaoSelecionada[i];
                        }
                        habilidades[5].sprite = habilidadeUmSelecionada[5];
                        break;
                    }
                case HabilidadesBasicas.PostoDeCura: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeUmNaoSelecionada[i];
                        }
                        habilidades[6].sprite = habilidadeUmSelecionada[6];
                        break;
                    }
                case HabilidadesBasicas.Escudo: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeUmNaoSelecionada[i];
                        }
                        habilidades[7].sprite = habilidadeUmSelecionada[7];
                        break;
                    }
                case HabilidadesBasicas.ConstrucaoDeParede: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeUmNaoSelecionada[i];
                        }
                        habilidades[8].sprite = habilidadeUmSelecionada[8];
                        break;
                    }
            }
        }
        else {
            switch (Global.HabilidadeDois) {
                case HabilidadesBasicas.Boomerang: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeDoisNaoSelecionada[i];
                        }
                        habilidades[0].sprite = habilidadeDoisSelecionada[0];
                        break;
                    }
                case HabilidadesBasicas.Bomba_Eletrica: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeDoisNaoSelecionada[i];
                        }
                        habilidades[1].sprite = habilidadeDoisSelecionada[1];
                        break;
                    }
                case HabilidadesBasicas.Tachinhas: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeDoisNaoSelecionada[i];
                        }
                        habilidades[2].sprite = habilidadeDoisSelecionada[2];
                        break;
                    }
                case HabilidadesBasicas.Boost: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeDoisNaoSelecionada[i];
                        }
                        habilidades[3].sprite = habilidadeDoisSelecionada[3];
                        break;
                    }
                case HabilidadesBasicas.Drone: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeDoisNaoSelecionada[i];
                        }
                        habilidades[4].sprite = habilidadeDoisSelecionada[4];
                        break;
                    }
                case HabilidadesBasicas.Distancia_Aumentada: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeDoisNaoSelecionada[i];
                        }
                        habilidades[5].sprite = habilidadeDoisSelecionada[5];
                        break;
                    }
                case HabilidadesBasicas.PostoDeCura: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeDoisNaoSelecionada[i];
                        }
                        habilidades[6].sprite = habilidadeDoisSelecionada[6];
                        break;
                    }
                case HabilidadesBasicas.Escudo: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeDoisNaoSelecionada[i];
                        }
                        habilidades[7].sprite = habilidadeDoisSelecionada[7];
                        break;
                    }
                case HabilidadesBasicas.ConstrucaoDeParede: {
                        for (int i = 0; i < habilidades.Length; i++) {
                            habilidades[i].sprite = habilidadeDoisNaoSelecionada[i];
                        }
                        habilidades[8].sprite = habilidadeDoisSelecionada[8];
                        break;
                    }
            }
        }
    }

    #region Habilidades de Boost
    public void HabilidadeBoost() {
        if (fileiraUm) {
            Global.HabilidadeUm = HabilidadesBasicas.Boost;
            Global.cliqueUm = true;
        }
        else {
            Global.HabilidadeDois = HabilidadesBasicas.Boost;
            Global.cliqueUm = false;
        }
    }
    public void HabilidadeGrandeImpacto() {
        if (fileiraUm) {
            Global.HabilidadeUm = HabilidadesBasicas.Drone;
            Global.cliqueUm = true;
        }
        else {
            Global.HabilidadeDois = HabilidadesBasicas.Drone;
            Global.cliqueUm = false;
        }
    }
    public void HabilidadeDistanciaMaxima() {
        if (fileiraUm) {
            Global.HabilidadeUm = HabilidadesBasicas.Distancia_Aumentada;
            Global.cliqueUm = true;
        }
        else {
            Global.HabilidadeDois = HabilidadesBasicas.Distancia_Aumentada;
            Global.cliqueUm = false;
        }
    }
    #endregion

    #region Habilidades de Suporte
    public void HabilidadeCura() {
        if (fileiraUm) {
            Global.HabilidadeUm = HabilidadesBasicas.PostoDeCura;
            Global.cliqueUm = true;
        }
        else {
            Global.HabilidadeDois = HabilidadesBasicas.PostoDeCura;
            Global.cliqueUm = false;
        }
    }
    public void HabilidadeParede() {
        if (fileiraUm) {
            Global.HabilidadeUm = HabilidadesBasicas.ConstrucaoDeParede;
            Global.cliqueUm = true;
        }
        else {
            Global.HabilidadeDois = HabilidadesBasicas.ConstrucaoDeParede;
            Global.cliqueUm = false;
        }
    }
    public void HabilidadeEscudo() {
        if (fileiraUm) {
            Global.HabilidadeUm = HabilidadesBasicas.Escudo;
            Global.cliqueUm = true;
        }
        else {
            Global.HabilidadeDois = HabilidadesBasicas.Escudo;
            Global.cliqueUm = false;
        }
    }
    #endregion

    #region Habilidade de Dano
    public void HabilidadeBoomerang() {
        if (fileiraUm) {
            Global.HabilidadeUm = HabilidadesBasicas.Boomerang;
            Global.cliqueUm = true;
        }
        else {
            Global.HabilidadeDois = HabilidadesBasicas.Boomerang;
            Global.cliqueUm = false;
        }
    }
    public void HabilidadeTaxinha() {
        if (fileiraUm) {
            Global.HabilidadeUm = HabilidadesBasicas.Tachinhas;
            Global.cliqueUm = true;
        }
        else {
            Global.HabilidadeDois = HabilidadesBasicas.Tachinhas;
            Global.cliqueUm = false;
        }
    }
    public void HabilidadeBombaDesarme() {
        if (fileiraUm) {
            Global.HabilidadeUm = HabilidadesBasicas.Bomba_Eletrica;
            Global.cliqueUm = true;
        }
        else {
            Global.HabilidadeDois = HabilidadesBasicas.Bomba_Eletrica;
            Global.cliqueUm = false;
        }
    }
    #endregion

    #endregion
}
