using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Global : MonoBehaviour
{
    #region Variaveis do Jogador
    public static float VidaMaxima = 10;
    public static float VelocidadeDeMovimento = 1.4f;
    public static float DanoGeral = 0.1f;
    public static float VelocidadeDeAtaque = 0.1f;
    public static float Recarga = 0.2f;
    public static float energia = 0;
    #endregion

    #region Permissões do Jogador
    public static bool JogadorPodeSeMover = true;
    public static bool JogadorPodeRodar = true;
    public static bool JogadorPodeAtirar = true;
    public static bool JogadorPodeUsarSupremo = true;
    public static bool JogadorPodeUsarHabilidade = true;
    #endregion

    #region Variaveis das Configurações
    public static bool cliqueUm = true;
    public static float volumeGeral = 0.5f;
    public static float volumeSFX = 0.5f;
    public static float volumeMusica = 0.5f;
    #endregion

    #region Variaveis do menu de personalização 
    public static int PontosTotaisParaInvestirEmStatus = 0;
    public static int VidaBase = 6;
    public static int VelocidadeDeMovimentoBase = 6;
    public static int VelocidadeDeAtaqueBase = 6;
    public static int DanoBase = 6;
    public static int RecargaBase = 6;
    public static TipoDeArmas ArmaBase = TipoDeArmas.Pistola;
    public static HabilidadesBasicas HabilidadeUm = HabilidadesBasicas.Boomerang;
    public static HabilidadesBasicas HabilidadeDois = HabilidadesBasicas.Tachinhas;
    public static Supremos supremo = Supremos.Foguete;
    #endregion

    #region Verificadores pro tutorial
    public static bool entradaNoJogoPelaPrimeiraVez = true;
    public static bool mudouOsStatus = false;
    #endregion

    public static bool cutscenAcontecendo;

    #region Variaveis de nível
    public static int vitoriaDosCapitulosCountdown = 0;
    public static bool toqueCutscenePosCapituloConcluido;
    public static int tentativasCapituloUm = 0;
    public static int tentativasCapituloDois = 0;
    public static int tentativasCapituloTres = 0;
    #endregion
}
