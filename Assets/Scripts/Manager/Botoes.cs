using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Botoes : MonoBehaviour
{
    #region Variáveis
    
    [SerializeField] float tempoDeDuracaoDaTelaDeLoading;
    [SerializeField] AudioManager aManager;
    [HideInInspector] public int capituloIndex;
    #endregion

    #region Métodos
    private void Start() {
        Time.timeScale = 1f;
    }


    public void Sair() {
        SaveSystem.SaveGame();
        Application.Quit();
    }

    public void BotaoSimDosCapitulos() {
        StartCoroutine(LoadScene(capituloIndex));
    }

    [SerializeField] GameObject loadingScene;
    public void BotaoQueTrocaDeCena(int index) {
        StartCoroutine(LoadScene(index));
    }
    IEnumerator LoadScene(int index) {

        SaveSystem.SaveGame();

        loadingScene.SetActive(true);

        AdicionarTentativas(index);

        aManager.mixerGERAL.stopAllEvents(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);

        DeletarDoKillsDaCena();

        yield return new WaitForSecondsRealtime(tempoDeDuracaoDaTelaDeLoading);

        AsyncOperation operation = SceneManager.LoadSceneAsync(index);


        //while (!operation.isDone) { -> essa parte é caso tenha que descrever algo acontecendo durante a tela de loading
        //    yield return null;
        //}
    }

    void AdicionarTentativas(int index) {
        switch (index) {
            case 1:
                Global.tentativasCapituloUm++;
                break;
            case 2:
                Global.tentativasCapituloDois++;
                break;  
            case 3:
                Global.tentativasCapituloTres++;
                break;
        }
    }
    void DeletarDoKillsDaCena() {
        Object[] objetosDaCena = Resources.FindObjectsOfTypeAll(typeof(GameObject));
        foreach (GameObject aux in objetosDaCena.Cast<GameObject>()) {
            aux.transform.DOKill();
        }
    }
    #endregion
}
