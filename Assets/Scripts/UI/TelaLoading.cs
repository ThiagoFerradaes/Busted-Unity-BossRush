using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TelaLoading : MonoBehaviour {
    [Header("Carregando")]
    [SerializeField] TextMeshProUGUI textoCarregando;
    [SerializeField] float tempoParaCadaPontinhoTextoCarregando;

    [Header("Bolas de feno")]
    [SerializeField] GameObject[] bolasDeFeno;
    [SerializeField] float tempoParaABolaPular;
    [SerializeField] float alturaDoPuloDaBola;
    [SerializeField] float duracaoDoPuloDaBola;
    [SerializeField] Vector3 rotacaoFinalBolaDeFeno;
    [SerializeField] float tempoDaRotacaoBolaDeFeno;

    [Header("Salvando")]
    [SerializeField] TextMeshProUGUI textoSalvando;
    [SerializeField] float tempoPiscaSalvando;

    [Header("Dicas")]
    [SerializeField] TextMeshProUGUI textoTituloDicas;
    [SerializeField] TextMeshProUGUI campoDicas;
    //[SerializeField] float tempoDeDuracaoDaDica;
    //[SerializeField] float tempoParaTrocarDica;
    [SerializeField, TextArea(2,6)] string[] dicas;
    int dicaAntiga = 1000;

    private void Start() {
        StartCoroutine(TextoCarregando());
        StartCoroutine(nameof(TextoSalvandoPiscando));
        RodarBolinhasDeFeno();
        EscolherDica();
        //StartCoroutine(nameof(PrimeiraDica));
    }
    IEnumerator TextoCarregando() {
        textoCarregando.text = "Carregando";
        yield return new WaitForSecondsRealtime(tempoParaCadaPontinhoTextoCarregando);
        textoCarregando.text = "Carregando.";
        yield return new WaitForSecondsRealtime(tempoParaCadaPontinhoTextoCarregando);
        textoCarregando.text = "Carregando..";
        yield return new WaitForSecondsRealtime(tempoParaCadaPontinhoTextoCarregando);
        textoCarregando.text = "Carregando...";
        yield return new WaitForSecondsRealtime(tempoParaCadaPontinhoTextoCarregando);
        StartCoroutine(TextoCarregando());
    }

    void RodarBolinhasDeFeno() {
        for (int i = 0; i < bolasDeFeno.Length; i++) {
            bolasDeFeno[i].transform.DOLocalRotate(rotacaoFinalBolaDeFeno, tempoDaRotacaoBolaDeFeno,
                RotateMode.FastBeyond360).SetUpdate(true).SetLoops(-1,
                LoopType.Restart).SetEase(Ease.Linear);
        }
    }

    IEnumerator TextoSalvandoPiscando() {
        for (float i = tempoPiscaSalvando; i >= 0; i -= Time.unscaledDeltaTime) { // Apagando
            textoSalvando.color = new Color(1, 1, 1, i / tempoPiscaSalvando);
            yield return null;
        }

        for (float j = 0; j <= tempoPiscaSalvando; j += Time.unscaledDeltaTime) { // Aparecendo
            textoSalvando.color = new Color(1, 1, 1, j / tempoPiscaSalvando);
            yield return null;
        }

        StartCoroutine(TextoSalvandoPiscando());
    }

    void EscolherDica() {
        int dicaEscolhida = EscolherUmaDica();
        textoTituloDicas.text = "Dica #" + (dicaEscolhida + 1);
        campoDicas.text = dicas[dicaEscolhida].ToString();
    }

    //IEnumerator PrimeiraDica() {
    //    int dicaEscolhida = EscolherUmaDica();
    //    textoTituloDicas.text = "Dica #" + (dicaEscolhida + 1);
    //    campoDicas.text = dicas[dicaEscolhida].ToString();
    //    yield return new WaitForSecondsRealtime(tempoDeDuracaoDaDica);

    //    StartCoroutine(TrocarDica());
    //}

    //IEnumerator TrocarDica() {

    //    for (float i = tempoParaTrocarDica; i >= 0; i -= Time.unscaledDeltaTime) { // Apagando
    //        textoTituloDicas.color = new Color(1, 1, 1, i / tempoParaTrocarDica);
    //        campoDicas.color = new Color(1, 1, 1, i / tempoParaTrocarDica);
    //        yield return null;
    //    }


    //    int dicaEscolhida = EscolherUmaDica();
    //    textoTituloDicas.text = "Dica #" + dicaEscolhida;
    //    campoDicas.text = dicas[dicaEscolhida].ToString();

    //    for (float j = 0; j <= tempoPiscaSalvando; j += Time.unscaledDeltaTime) { // Aparecendo
    //        textoTituloDicas.color = new Color(1, 1, 1, j / tempoParaTrocarDica);
    //        campoDicas.color = new Color(1, 1, 1, j / tempoParaTrocarDica);
    //        yield return null;
    //    }

    //    yield return new WaitForSecondsRealtime(tempoDeDuracaoDaDica);
    //    StartCoroutine(TrocarDica());

    //}

    int EscolherUmaDica() {
        int dicaEscolhida = Random.Range(0, dicas.Length);
        if (dicaEscolhida == dicaAntiga) {
            dicaEscolhida++;
            if (dicaEscolhida >= dicas.Length) {
                dicaEscolhida = 0;
            }
        }
        return dicaEscolhida;
    }

    private void OnDisable() {
        DOTween.KillAll();
    }
}
