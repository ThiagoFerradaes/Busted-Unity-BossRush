using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System;

public class Controller : MonoBehaviour {
    #region Variaveis
    Vector3 direction;
    [HideInInspector] public Vector3 mouseDirection;
    Supremos supremoAtual;
    HabilidadesBasicas habilidadeUm;
    HabilidadesBasicas habilidadeDois;
    TipoDeArmas armaAtual;

    public static event Action OnDeath;
    public static event Action OnBeginDeath;


    [Header("Componentes")]
    public Animator anim;
    [SerializeField] CharacterController cc;
    public GameObject rotacionador;
    [SerializeField] Camera cam;
    [SerializeField] LayerMask layerDoChao;
    public UIdeCombate uiCombate;
    public Energia energia;
    [SerializeField] HabilidadesDescricao descricaoDasHabilidades;
    [SerializeField] SupremosDescricao descricaoDosSupremos;
    public Vida vidaDoJogador;
    [SerializeField] GameObject pistola;
    [SerializeField] GameObject rifle;
    [SerializeField] GameObject escopeta;

    [Header("Atributos do dash")]
    [SerializeField] float duracaoDoDash;
    [SerializeField] float velocidadeDoDash;
    [SerializeField] float cooldownDoDash;
    bool estouEmDash = false;

    [Header("Atributos do tiro base")]
    [SerializeField] GameObject balaPistola;
    [SerializeField] GameObject balaRifle;
    [SerializeField] GameObject balaEspingarda;
    public Transform spawnDoTiro;
    [SerializeField] int tamanhoDoPooling;
    readonly List<GameObject> listaPooling = new();
    bool podeAtirarBase = true;
    [HideInInspector] public GameObject balaPreFab;
    [HideInInspector] public float cooldownDoTiroBase;

    [Header("Menu")]
    [SerializeField] GameObject menuObjeto;
    public bool tutorial;
    bool menuDesligado = true;

    [Header("Habilidades e Supremos")]
    [SerializeField] HabilidadesDescricao habilidades;
    [SerializeField] SupremosDescricao supremos;

    [Header("AUDIO")]
    public new AudioManager audio;

    // Movimentação
    [HideInInspector] public float velocidadeDeMovimentoTotal;
    bool morto;
    #endregion

    #region Métodos Básicos
    void Start() {
        direction = Vector3.zero;

        TrocarBalaPreFab();

        ResetDeVariáveis();

        DefinirVelocidadeDeMovimento();


    }
    void ResetDeVariáveis() {
        menuDesligado = true;
        estouEmDash = false;
        podeAtirarBase = true;
        Global.JogadorPodeRodar = true;
        Global.JogadorPodeAtirar = true;
        Global.JogadorPodeUsarHabilidade = true;
        Global.JogadorPodeUsarSupremo = true;
        Global.energia = 0;

        transform.rotation = Quaternion.Euler(0, 270, 0);

        if (!tutorial) {
            Global.cutscenAcontecendo = true;
        }
        else {
            Global.cutscenAcontecendo = false;
        }

        if (!Global.entradaNoJogoPelaPrimeiraVez) {
            Global.JogadorPodeSeMover = true;
        }
    }
    void DefinirVelocidadeDeMovimento() {
        velocidadeDeMovimentoTotal = (6 + (Global.VelocidadeDeMovimento * Global.VelocidadeDeMovimentoBase));
    }
    void Update() {
        if (Global.JogadorPodeSeMover && !Global.cutscenAcontecendo) {
            Andar();
            Rotacionando();
        }
        if (vidaDoJogador.vidaAtual <= 0 && !morto) {
            OnBeginDeath?.Invoke();
            StartCoroutine(CorrotinaDeMorte());
        }

    }

    IEnumerator CorrotinaDeMorte() {
        morto = true;
        anim.SetTrigger("Death");
        Global.JogadorPodeRodar = false;
        Global.JogadorPodeSeMover = false;

        AnimatorStateInfo animInfo = anim.GetCurrentAnimatorStateInfo(2);

        do {
            yield return null;
            animInfo = anim.GetCurrentAnimatorStateInfo(2);
        } while (!animInfo.IsName("Death"));

        do {
            yield return null;
            animInfo = anim.GetCurrentAnimatorStateInfo(2);
        } while (animInfo.normalizedTime < 1);


        foreach (EventInstance aux in audio.dicionarioMusica.Values) {
            aux.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }
        audio.LigarMusica(audio.musicaMorte);

        OnDeath?.Invoke();

    }
    #endregion

    #region Métodos de Movimentação
    public void Andar() {
        if (Global.JogadorPodeSeMover) {
            cc.Move(Time.deltaTime * velocidadeDeMovimentoTotal * direction);
            Vector3 localDirection = rotacionador.transform.InverseTransformDirection(direction);
            float velocidadeEmX = localDirection.z * velocidadeDeMovimentoTotal;
            float velocidadeEmY = localDirection.x * velocidadeDeMovimentoTotal;
            // Esse número 6 do cáculo é a velocidade mínima do jogador
            anim.SetFloat("VelocidadeX", velocidadeEmX);
            anim.SetFloat("VelocidadeY", velocidadeEmY);
        }
    }
    void Rotacionando() {
        if (Global.JogadorPodeSeMover && Global.JogadorPodeRodar) {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit raycast)) {
                mouseDirection = raycast.point;
            }
            Vector3 rotacao = mouseDirection - transform.position;
            float angulo = Mathf.Atan2(rotacao.x, rotacao.z) * Mathf.Rad2Deg - 90f;
            rotacionador.transform.rotation = Quaternion.Euler(0, angulo, 0);
        }
    }
    IEnumerator Dash() {
        estouEmDash = true;
        Vector3 aux = rotacionador.transform.right;
        Vector3 localDirection = rotacionador.transform.InverseTransformDirection(direction);
        float tempoInicialDoDash = Time.time;
        float altura = anim.transform.localPosition.y;

        if (direction != Vector3.zero && localDirection.x < 0.8f) { // jogador andando sem ser para frente
            anim.SetTrigger("Jump");
            anim.applyRootMotion = true;
        }
        else { // jogador parado || andando para frente
            anim.SetTrigger("Rolamento");
        }

        while (Time.time < tempoInicialDoDash + duracaoDoDash) {
            vidaDoJogador.possoLevarDano = false;
            if (direction != Vector3.zero) { // caso o jogador esteja andando
                cc.Move(direction * velocidadeDoDash * Time.deltaTime);
                
            }
            else { // caso o jogador esteja parado
                cc.Move(aux * velocidadeDoDash * Time.deltaTime);
            }
            yield return null;
        }

        anim.applyRootMotion = false;
        anim.transform.localPosition = new Vector3(0, altura, 0);


        vidaDoJogador.possoLevarDano = true;

        yield return new WaitForSecondsRealtime(cooldownDoDash);
        estouEmDash = false;
    }
    #endregion

    #region Métodos do Input
    public void OnMenu(InputAction.CallbackContext txt) {
        if (txt.performed && !Global.cutscenAcontecendo) {
            menuDesligado = !menuDesligado;
            if (!menuDesligado) {
                Pause();
            }
            else {
                UnPause();
            }
        }
    }
    public void OnMove(InputAction.CallbackContext txt) {
        Vector2 aux = txt.ReadValue<Vector2>();
        direction.x = aux.x;
        direction.z = aux.y;
    }
    public void OnDash(InputAction.CallbackContext txt) {
        if (txt.performed && !Global.cutscenAcontecendo) {
            if (!estouEmDash) {
                StartCoroutine(Dash());
            }
        }
    }
    public void OnHabilidadeUm(InputAction.CallbackContext txt) {
        if (txt.performed && !Global.cutscenAcontecendo && Global.JogadorPodeUsarHabilidade) {
            habilidades.UsarHabilidadeUm();
        }
    }
    public void OnHabilidadeDois(InputAction.CallbackContext txt) {
        if (txt.performed && !Global.cutscenAcontecendo && Global.JogadorPodeUsarHabilidade) {
            habilidades.UsarHabilidadeDois();
        }
    }
    public void OnUltimate(InputAction.CallbackContext txt) {
        if (txt.performed && !Global.cutscenAcontecendo && Global.JogadorPodeUsarSupremo) {
            supremos.UsarSupremo();
        }
    }
    public void OnFire(InputAction.CallbackContext txt) {
        if (txt.performed && !Global.cutscenAcontecendo && Global.JogadorPodeAtirar) {
            if (podeAtirarBase && !EventSystem.current.IsPointerOverGameObject()) {
                StartCoroutine(TiroBase());
            }
        }
    }
    #endregion

    #region Métodos do Tiro
    IEnumerator TiroBase() {
        podeAtirarBase = false;
        GameObject aux = Pooling();
        if (aux != null) {
            aux.transform.SetPositionAndRotation(spawnDoTiro.position, spawnDoTiro.rotation);
            aux.SetActive(true);
        }
        audio.LigarSomTiro();
        yield return new WaitForSecondsRealtime(cooldownDoTiroBase);
        podeAtirarBase = true;
    }
    private GameObject Pooling() {
        for (int i = 0; i < listaPooling.Count; i++) {
            if (!listaPooling[i].activeInHierarchy) {
                return listaPooling[i];
            }
        }
        return null;
    }
    void TrocarBalaPreFab() {
        switch (Global.ArmaBase) { // Vendo qual é o tipo de arma
            case TipoDeArmas.Pistola:
                balaPreFab = balaPistola;
                pistola.SetActive(true);
                rifle.SetActive(false);
                escopeta.SetActive(false);
                anim.SetBool("Pistol", true);
                break;
            case TipoDeArmas.Rifle:
                balaPreFab = balaRifle;
                pistola.SetActive(false);
                rifle.SetActive(true);
                escopeta.SetActive(false);
                anim.SetBool("Pistol", false);
                break;
            case TipoDeArmas.Espingarda:
                balaPreFab = balaEspingarda;
                pistola.SetActive(false);
                rifle.SetActive(false);
                escopeta.SetActive(true);
                anim.SetBool("Pistol", false);
                break;
        }

        // decidindo o cooldown do tiro com base na arma
        float cooldownEspecifico = balaPreFab.GetComponent<TiroBase>().cooldownEntreOsTiros;
        cooldownDoTiroBase = cooldownEspecifico - (0.1f * Global.VelocidadeDeAtaqueBase);

        if (tutorial) {
            if (descricaoDasHabilidades.boostLigado) {
                cooldownDoTiroBase /= (descricaoDasHabilidades.modificacaoDaVelocidadeDeAtaque * Global.VelocidadeDeAtaqueBase);
            }
            if (descricaoDosSupremos.calorLigado) {
                cooldownDoTiroBase /= ((0.1f + descricaoDosSupremos.buffVelocidadeDeAtaqueCalor) * Global.VelocidadeDeAtaqueBase);
            }
        }

        listaPooling.Clear();
        TiroBase[] tiros = FindObjectsOfType<TiroBase>(true);
        foreach (TiroBase tiro in tiros) {
            tiro?.Destruir();
        }

        for (int i = 0; i < tamanhoDoPooling; i++) { // Criando uma lista nova de acordo com a arma
            GameObject aux = Instantiate(balaPreFab);
            aux.SetActive(false);
            listaPooling.Add(aux);
        }
    }
    #endregion

    #region Métodos públicos

    public void UnPause() {
        menuDesligado = true;
        Time.timeScale = 1f;
        menuObjeto.SetActive(false);

        // Pausando sfxs
        foreach (KeyValuePair<EventReference, EventInstance> evento in audio.dicionarioSFX) {
            evento.Value.setPaused(false);
        }

        // Verificando se o supremo mudou
        if (tutorial && supremoAtual != Global.supremo) {
            supremos.DefinirSupremo();
        }

        // Verificando se as habilidades mudaram
        if (tutorial) {
            if (habilidadeUm != Global.HabilidadeUm && habilidadeDois == Global.HabilidadeDois) {
                habilidades.DefinirHabilidade(0, habilidadeUm, habilidadeDois);
            }
            else if (habilidadeUm == Global.HabilidadeUm && habilidadeDois != Global.HabilidadeDois) {
                habilidades.DefinirHabilidade(1, habilidadeUm, habilidadeDois);
            }
            else if (habilidadeUm != Global.HabilidadeUm && habilidadeDois != Global.HabilidadeDois) {
                habilidades.DefinirHabilidade(2, habilidadeUm, habilidadeDois);
            }
        }

        // Verificando se os status mudaram
        if (tutorial && Global.mudouOsStatus == true) {
            TrocarBalaPreFab();
            DefinirVelocidadeDeMovimento();
            Global.mudouOsStatus = false;
        }

        // Verificando se a arma mudou
        if (armaAtual != Global.ArmaBase) {
            TrocarBalaPreFab();
        }
        Global.JogadorPodeSeMover = true;
    }
    public void Pause() {
        menuDesligado = false;
        Time.timeScale = 0f;
        menuObjeto.SetActive(true);
        Global.JogadorPodeSeMover = false;
        foreach (KeyValuePair<EventReference, EventInstance> evento in audio.dicionarioSFX) {
            string eventPath = evento.Key.ToString();
            if (!eventPath.Contains("UI")) {
                evento.Value.setPaused(true);
            }
        }
        // Registando as habilidades, supremos e arma atuais
        supremoAtual = Global.supremo;
        habilidadeUm = Global.HabilidadeUm;
        habilidadeDois = Global.HabilidadeDois;
        armaAtual = Global.ArmaBase;
    }

    public void CutsceneOn() {
        Global.cutscenAcontecendo = true;
    }
    public void CutsceneOff() {
        Global.cutscenAcontecendo = false;
    }
    #endregion
}
