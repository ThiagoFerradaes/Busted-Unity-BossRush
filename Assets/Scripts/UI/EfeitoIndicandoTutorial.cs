using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EfeitoIndicandoTutorial : MonoBehaviour
{
    [SerializeField] float tempoParaCadaPiscada;
    Image imagem;

    private void Start() {
        imagem = GetComponent<Image>();
        StartCoroutine(nameof(Piscando));
    }

    IEnumerator Piscando() {
        //imagem.enabled = false;
        //yield return new WaitForSeconds(tempoParaCadaPiscada);
        //imagem.enabled = true;
        //yield return new WaitForSeconds(tempoParaCadaPiscada);


        for (float j = 0; j <= tempoParaCadaPiscada; j += Time.deltaTime) {
            imagem.GetComponent<Image>().color = new Color(1, 1, 1, j / tempoParaCadaPiscada);
            yield return null;
        }

        for (float k = tempoParaCadaPiscada; k >= 0; k -= Time.deltaTime) {
            imagem.GetComponent<Image>().color = new Color(1, 1, 1, k / tempoParaCadaPiscada);
            yield return null;
        }

        StartCoroutine(nameof(Piscando));
    }
}
