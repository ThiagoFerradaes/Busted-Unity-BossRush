using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumerosCutscene : MonoBehaviour
{
    [SerializeField] AudioManager aManager;
    [SerializeField] int number;
    private void Start() {
        transform.DOKill();
        transform.DOScale(3f, 1);
    }

    private void OnEnable() {
        switch (number) {
            case 1:
                aManager.TocarSomDoJogo(aManager.somUINumeroUm);
                break;
            case 2:
                aManager.TocarSomDoJogo(aManager.somUINumeroDois);
                break;
            case 3:
                aManager.TocarSomDoJogo(aManager.somUINumeroTres);
                break;
        }
    }
}
