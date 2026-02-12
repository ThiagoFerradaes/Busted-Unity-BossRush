using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    // Parte de audio
    public float volumeSFX;
    public float volumeMusica;
    public float volumeGeral;

    // Parte de personalização de habilidades
    public string nomeDaArma;
    public string nomeDaHabilidadeUm;
    public string nomeDaHabilidadeDois;
    public string nomeDoSupremo;

    // Parte de personalização de status
    public int vida;
    public int velocidadeDeAtaque;
    public int velocidadeDeMovimento;
    public int dano;
    public int recargaDeEnergia;

    // Tentativas nos capitulos
    public int tentativasCapituloUm;
    public int tentativasCapituloDois;
    public int tentativasCapituloTres;

    // Booleanas importantes
    public bool primeiraVezNoJogo;
    public int contagemDeCapitulos;

    // Parte do mapeamento de teclas


    public SaveData() {
        // Parte de audio
        volumeSFX = Global.volumeSFX;
        volumeMusica = Global.volumeMusica;
        volumeGeral = Global.volumeGeral;

        // Parte de personalização de habilidades
        nomeDaArma = Global.ArmaBase.ToString();
        nomeDaHabilidadeUm = Global.HabilidadeUm.ToString();
        nomeDaHabilidadeDois = Global.HabilidadeDois.ToString();
        nomeDoSupremo = Global.supremo.ToString();

        // Parte de personalização de status
        vida = Global.VidaBase;
        velocidadeDeAtaque = Global.VelocidadeDeAtaqueBase;
        velocidadeDeMovimento = Global.VelocidadeDeMovimentoBase;
        dano = Global.DanoBase;
        recargaDeEnergia = Global.RecargaBase;

        // Tentativas nos capitulos
        tentativasCapituloUm = Global.tentativasCapituloUm;
        tentativasCapituloDois = Global.tentativasCapituloDois;
        tentativasCapituloTres = Global.tentativasCapituloTres;

        // Booleanas importantes
        primeiraVezNoJogo = Global.entradaNoJogoPelaPrimeiraVez;
        contagemDeCapitulos = Global.vitoriaDosCapitulosCountdown;
    }
}
