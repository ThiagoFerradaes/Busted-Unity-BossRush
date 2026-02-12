using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

public class PostProcessingManager : MonoBehaviour
{
    [Header("PostP Bones Corrosion")]
    [SerializeField] PostProcessVolume postPCorrompido;
    [SerializeField] float intervaloDasPiscadasCorrompido;



    private void OnEnable() {
        Bones.OnCorrosion += FlashScreen;
    }

    private void OnDisable() {
        Bones.OnCorrosion -= FlashScreen;
    }
    public void FlashScreen() {

        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine() {

        float tempoPassado = 0f;
        while (tempoPassado < intervaloDasPiscadasCorrompido) {
            tempoPassado += Time.deltaTime;
            postPCorrompido.weight = Mathf.Lerp(0f, 1f, tempoPassado / intervaloDasPiscadasCorrompido);
            yield return null;
        }

        tempoPassado = 0f;
        while (tempoPassado < intervaloDasPiscadasCorrompido) {
            tempoPassado += Time.deltaTime;
            postPCorrompido.weight = Mathf.Lerp(1f, 0f, tempoPassado / intervaloDasPiscadasCorrompido);
            yield return null;
        }

        StartCoroutine(FlashRoutine());
    }
}
