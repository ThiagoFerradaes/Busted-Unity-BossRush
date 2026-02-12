using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PPManager : MonoBehaviour {
    [SerializeField] PostProcessVolume postProcessVermelhoDano;
    [SerializeField] float tempoDeDuracaoDoPostProcessing;
    [SerializeField] float cameraShakeDuration;
    [SerializeField] float magnitudeOfCameraShake;

    bool estaNaCorrotina;


    private void OnEnable() {
        Vida.OnPlayerDamage += LigarPostProcessVermelhoETremerACamera;
    }

    private void OnDisable() {
        Vida.OnPlayerDamage -= LigarPostProcessVermelhoETremerACamera;
    }

    void LigarPostProcessVermelhoETremerACamera() {
        if (!estaNaCorrotina) {
            StartCoroutine(PostProcessing());
            StartCoroutine(CameraShake(cameraShakeDuration, magnitudeOfCameraShake));
        }
    }

    IEnumerator PostProcessing() {
        estaNaCorrotina = true;

        for (float i = 0; i < tempoDeDuracaoDoPostProcessing; i += Time.deltaTime) {
            yield return null;
            postProcessVermelhoDano.weight = Mathf.Clamp01(i / tempoDeDuracaoDoPostProcessing);
        }

        for (float i = tempoDeDuracaoDoPostProcessing; i > 0; i -= Time.deltaTime) {
            yield return null;
            postProcessVermelhoDano.weight = Mathf.Clamp01(i / tempoDeDuracaoDoPostProcessing);
        }

        estaNaCorrotina = false;
    }

    IEnumerator CameraShake(float duration, float magnitude) {
        Vector3 originalPosition = transform.localPosition;

        float elapsed = 0.0f;

        while (elapsed < duration) {
            float offsetX = Random.Range(-1f, 1f) * magnitude;
            float offsetY = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = originalPosition + new Vector3(offsetX, offsetY, 0);

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = originalPosition;
    }


}
