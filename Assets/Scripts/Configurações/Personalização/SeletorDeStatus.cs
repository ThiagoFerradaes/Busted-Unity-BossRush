using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SeletorDeStatus : MonoBehaviour {

    #region Variáveis
    [SerializeField] TipoDeStatusPersonalizacao tipoDeStatus;
    [SerializeField] Image[] pontosDaBarra;
    [SerializeField] Sprite[] spritesDasBarrinhasDesligadas;
    [SerializeField] Sprite[] spritesDasBarrinhasLigadas;
    [SerializeField] int pontoMinimo;
    [SerializeField] int pontoMaximo;
    [SerializeField] AudioManager aManager;
    #endregion

    #region Métodos
    private void OnEnable() {
        LigarBarrinhas();
    }
    private void LigarBarrinhas() {
        switch (tipoDeStatus) {
            case TipoDeStatusPersonalizacao.Vida: {
                    for (int i = 0; i < pontosDaBarra.Length; i++) {
                        pontosDaBarra[i].sprite = spritesDasBarrinhasDesligadas[i];
                    }
                    for (int i = 0; i < Global.VidaBase; i++) {
                        pontosDaBarra[i].sprite = spritesDasBarrinhasLigadas[i];
                    }
                    break;
                }
            case TipoDeStatusPersonalizacao.VelocidadeDeMovimento: {
                    for (int i = 0; i < pontosDaBarra.Length; i++) {
                        pontosDaBarra[i].sprite = spritesDasBarrinhasDesligadas[i];
                    }
                    for (int i = 0; i < Global.VelocidadeDeMovimentoBase; i++) {
                        pontosDaBarra[i].sprite = spritesDasBarrinhasLigadas[i];
                    }
                    break;
                }
            case TipoDeStatusPersonalizacao.VelocidadeDeAtaque: {
                    for (int i = 0; i < pontosDaBarra.Length; i++) {
                        pontosDaBarra[i].sprite = spritesDasBarrinhasDesligadas[i];
                    }
                    for (int i = 0; i < Global.VelocidadeDeAtaqueBase; i++) {
                        pontosDaBarra[i].sprite = spritesDasBarrinhasLigadas[i];
                    }
                    break;
                }
            case TipoDeStatusPersonalizacao.Dano: {
                    for (int i = 0; i < pontosDaBarra.Length; i++) {
                        pontosDaBarra[i].sprite = spritesDasBarrinhasDesligadas[i];
                    }
                    for (int i = 0; i < Global.DanoBase; i++) {
                        pontosDaBarra[i].sprite = spritesDasBarrinhasLigadas[i];
                    }
                    break;
                }
            case TipoDeStatusPersonalizacao.Recarga: {
                    for (int i = 0; i < pontosDaBarra.Length; i++) {
                        pontosDaBarra[i].sprite = spritesDasBarrinhasDesligadas[i];
                    }
                    for (int i = 0; i < Global.RecargaBase; i++) {
                        pontosDaBarra[i].sprite = spritesDasBarrinhasLigadas[i];
                    }
                    break;
                }
        }
    }
    public void Adicionar() {
        switch (tipoDeStatus) {
            case TipoDeStatusPersonalizacao.Vida: {
                    if (Global.VidaBase < pontoMaximo && Global.PontosTotaisParaInvestirEmStatus > 0) {
                        Global.VidaBase++;
                        Global.PontosTotaisParaInvestirEmStatus--;
                        LigarBarrinhas();
                        break;
                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.VelocidadeDeMovimento: {
                    if (Global.VelocidadeDeMovimentoBase < pontoMaximo && Global.PontosTotaisParaInvestirEmStatus > 0) {
                        Global.VelocidadeDeMovimentoBase++;
                        Global.PontosTotaisParaInvestirEmStatus--;
                        LigarBarrinhas();
                        break;
                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.VelocidadeDeAtaque: {
                    if (Global.VelocidadeDeAtaqueBase < pontoMaximo && Global.PontosTotaisParaInvestirEmStatus > 0 ) {
                        Global.VelocidadeDeAtaqueBase++;
                        Global.PontosTotaisParaInvestirEmStatus--;
                        LigarBarrinhas();
                        break;
                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.Dano: {
                    if (Global.DanoBase < pontoMaximo && Global.PontosTotaisParaInvestirEmStatus > 0) {
                        Global.DanoBase++;
                        Global.PontosTotaisParaInvestirEmStatus--;
                        LigarBarrinhas();
                        break;
                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.Recarga: {
                    if (Global.RecargaBase < pontoMaximo && Global.PontosTotaisParaInvestirEmStatus > 0) {
                        Global.RecargaBase++;
                        Global.PontosTotaisParaInvestirEmStatus--;
                        LigarBarrinhas();
                        break;
                    }
                    else {
                        break;
                    }
                }
        }
        Global.mudouOsStatus = true;
        aManager.TocarSomDoJogo(aManager.somUIMouseClickHab);
    }
    public void Reduzir() {
        switch (tipoDeStatus) {
            case TipoDeStatusPersonalizacao.Vida: {
                    if (Global.VidaBase > pontoMinimo) {
                        Global.VidaBase--;
                        Global.PontosTotaisParaInvestirEmStatus++;
                        LigarBarrinhas();
                        break;
                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.VelocidadeDeMovimento: {
                    if (Global.VelocidadeDeMovimentoBase > pontoMinimo) {
                        Global.VelocidadeDeMovimentoBase--;
                        Global.PontosTotaisParaInvestirEmStatus++;
                        LigarBarrinhas();
                        break;
                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.VelocidadeDeAtaque: {
                    if (Global.VelocidadeDeAtaqueBase > pontoMinimo) {
                        Global.VelocidadeDeAtaqueBase--;
                        Global.PontosTotaisParaInvestirEmStatus++;
                        LigarBarrinhas();
                        break;
                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.Dano: {
                    if (Global.DanoBase > pontoMinimo) {
                        Global.DanoBase--;
                        Global.PontosTotaisParaInvestirEmStatus++;
                        LigarBarrinhas();
                        break;
                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.Recarga: {
                    if (Global.RecargaBase > pontoMinimo) {
                        Global.RecargaBase--;
                        Global.PontosTotaisParaInvestirEmStatus++;
                        LigarBarrinhas();
                        break;
                    }
                    else {
                        break;
                    }
                }
        }
        Global.mudouOsStatus = true;
         aManager.TocarSomDoJogo(aManager.somUIMouseClickHab);
    }
    public void ClicouDiretoNaBarrinha(int aux) {
        switch (tipoDeStatus) {
            case TipoDeStatusPersonalizacao.Vida: {
                    int diferenca = Global.VidaBase - aux;
                    if (Global.PontosTotaisParaInvestirEmStatus + diferenca >= 0) {

                        Global.PontosTotaisParaInvestirEmStatus += diferenca;
                        Global.VidaBase = aux;
                        LigarBarrinhas();
                        break;


                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.VelocidadeDeMovimento: {
                    int diferenca = Global.VelocidadeDeMovimentoBase - aux;
                    if (Global.PontosTotaisParaInvestirEmStatus + diferenca >= 0) {

                        Global.PontosTotaisParaInvestirEmStatus += diferenca;
                        Global.VelocidadeDeMovimentoBase = aux;
                        LigarBarrinhas();
                        break;

                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.VelocidadeDeAtaque: {
                    int diferenca = Global.VelocidadeDeAtaqueBase - aux;
                    if (Global.PontosTotaisParaInvestirEmStatus + diferenca >= 0) {

                        Global.PontosTotaisParaInvestirEmStatus += diferenca;
                        Global.VelocidadeDeAtaqueBase = aux;
                        LigarBarrinhas();
                        break;

                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.Dano: {
                    int diferenca = Global.DanoBase - aux;
                    if (Global.PontosTotaisParaInvestirEmStatus + diferenca >= 0) {

                        Global.PontosTotaisParaInvestirEmStatus += diferenca;
                        Global.DanoBase = aux;
                        LigarBarrinhas();
                        break;

                    }
                    else {
                        break;
                    }
                }
            case TipoDeStatusPersonalizacao.Recarga: {
                    int diferenca = Global.RecargaBase - aux;
                    if (Global.PontosTotaisParaInvestirEmStatus + diferenca >= 0) {

                        Global.PontosTotaisParaInvestirEmStatus += diferenca;
                        Global.RecargaBase = aux;
                        LigarBarrinhas();
                        break;

                    }
                    else {
                        break;
                    }
                }
        }
        Global.mudouOsStatus = true;
        aManager.TocarSomDoJogo(aManager.somUIMouseClick);
    }
    #endregion
}
