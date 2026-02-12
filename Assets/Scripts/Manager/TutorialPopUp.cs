using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialPopUp : MonoBehaviour {
    [SerializeField] GameObject[] paginasDoTutorial;
    [SerializeField] GameObject botaoFecharPrimeiraVez;
    [SerializeField] GameObject botaoFecharNormal;
    [SerializeField] AudioManager aManager;

    [Header("Textos")]
    [SerializeField] InputActionAsset mapaDeAcoes;
    [SerializeField] TextMeshProUGUI textoDeMovimentacao;
    [SerializeField] TextMeshProUGUI textoDash;
    [SerializeField] TextMeshProUGUI textoHabilidades;
    [SerializeField] TextMeshProUGUI textoSupremo;
    [SerializeField] TextMeshProUGUI textoTiro;
    private void OnEnable() {

        DecidindoAPaginaInicial();

        DecidindoBotaoDeFechar();

        EscreverTextos();
    }
    void DecidindoAPaginaInicial() {
        foreach (GameObject go in paginasDoTutorial) {
            go.SetActive(false);
        }
        paginasDoTutorial[0].SetActive(true);
    }
    void DecidindoBotaoDeFechar() {
        if (Global.entradaNoJogoPelaPrimeiraVez) {
            botaoFecharNormal.SetActive(false);
            botaoFecharPrimeiraVez.SetActive(true);
        }
        else {
            botaoFecharNormal.SetActive(true);
            botaoFecharPrimeiraVez.SetActive(false);
        }
    }
    public void PassarPagina(int numeroDaPaginaQueVira) {
        paginasDoTutorial[numeroDaPaginaQueVira - 1].SetActive(false);
        paginasDoTutorial[numeroDaPaginaQueVira].SetActive(true);
    }
    public void VoltarPagina(int numeroDaPaginaQueVira) {
        paginasDoTutorial[numeroDaPaginaQueVira + 1].SetActive(false);
        paginasDoTutorial[numeroDaPaginaQueVira].SetActive(true);
    }
    void EscreverTextos() {
        // Pegando as teclas do WASD e dash
        string paraFrente = GetBindingDisplayStringOrCompositeName("up", mapaDeAcoes.FindAction("Move"));
        string paraBaixo = GetBindingDisplayStringOrCompositeName("down", mapaDeAcoes.FindAction("Move"));
        string paraDireita = GetBindingDisplayStringOrCompositeName("right", mapaDeAcoes.FindAction("Move"));
        string paraEsquerda = GetBindingDisplayStringOrCompositeName("left", mapaDeAcoes.FindAction("Move"));
        string dash = mapaDeAcoes.FindAction("Rolamento").GetBindingDisplayString();

        // Pegando teclas das habilidades
        string tiro = mapaDeAcoes.FindAction("Fire").GetBindingDisplayString();
        string habilidadeUm = mapaDeAcoes.FindAction("HabilidadeUm").GetBindingDisplayString();
        string habilidadeDois = mapaDeAcoes.FindAction("HabilidadeDois").GetBindingDisplayString();
        string supremo = mapaDeAcoes.FindAction("Supremo").GetBindingDisplayString();

        // Escrevendo textos
        textoDeMovimentacao.text = paraFrente + " " + paraEsquerda + " " + paraBaixo
            + " " + paraDireita + " -> Movimentação";

        textoDash.text = dash + "-> Desviar";

        if (tiro == "LMB") {
            tiro = "Botão esquerdo do mouse";
        }
        else if (tiro == "RMB") {
            tiro = "Botão direito do mouse";
        }
        textoTiro.text = tiro + " -> Tiro";

        textoHabilidades.text = habilidadeUm + " / " + habilidadeDois + " -> Usar habilidades";
        textoSupremo.text = supremo + " -> Usar o supremo";

    }

    public string GetBindingDisplayStringOrCompositeName(string bindingName, InputAction action) {
        int count = action.bindings.Count;
        for (int i = 0; i < count; i++) {
            // Procurando na lista de bindings da acao
            InputBinding binding = action.bindings[i];

            // Verificando se o binding atual é o que a gente ta procurando
            bool isBindingMatchingScheme = (binding.name == bindingName);

            // Se for o que a gente ta procurando e não for um binding composto retorna ele
            if (isBindingMatchingScheme && !binding.isComposite && !binding.isPartOfComposite) {
                return action.GetBindingDisplayString(i);
            }

            // Caso o binding seja composto
            bool isNextBindingWithinRange = i + 1 < count; // Quando o binding é composto, o próximo na fila 
                                                           // é filho dele

            if (isNextBindingWithinRange && binding.isComposite||binding.isPartOfComposite) {
                InputBinding nextBinding = action.bindings[i + 1];
                bool isNextBindingMatchingScheme = (nextBinding.name == bindingName);
                if (isNextBindingMatchingScheme) {
                    return action.GetBindingDisplayString(i + 1);
                }
            }
        }
        return string.Empty;
    }

    public void MouseOverSound() {
        aManager.TocarSomDoJogo(aManager.somUIMouseOverButtonPers);
    }
    public void MouseClickSound() {
        aManager.TocarSomDoJogo(aManager.somUIMouseClickPers);
    }
    public void MouseOverSoundPages() {
        aManager.TocarSomDoJogo(aManager.somUIMouseOverButton);
    }
    public void MouseClickSoundPages() {
        aManager.TocarSomDoJogo(aManager.somUIMouseClick);
    }
}
