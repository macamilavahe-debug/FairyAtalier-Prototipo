using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicaManager : MonoBehaviour
{
    public static MusicaManager Instancia { get; private set; }

    [Header("Fuentes de Audio")]
    public AudioSource fuenteMusica;
    public AudioSource fuenteSFX;

    [Header("Música por Escena / Contexto")]
    public AudioClip musicaMenus;
    public AudioClip musicaGameplay;
    public AudioClip musicaMinijuego;

    [Header("Efectos de Sonido (SFX)")]
    public AudioClip sfxRecibirMonedas;
    public AudioClip sfxPocionPreparada;
    public AudioClip sfxVictoriaNivel;
    public AudioClip sfxDerrotaNivel;
    public AudioClip sfxBotonClick;

    [Header("Volúmenes")]
    [Range(0f, 1f)] public float volumenMusica = 0.5f;
    [Range(0f, 1f)] public float volumenSFX = 0.8f;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        ConfigurarFuentes();
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDestroy()
    {
        if (Instancia == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
        }
    }

    void ConfigurarFuentes()
    {
        if (fuenteMusica == null)
        {
            fuenteMusica = gameObject.AddComponent<AudioSource>();
        }
        fuenteMusica.loop = true;
        fuenteMusica.playOnAwake = false;
        fuenteMusica.volume = volumenMusica;

        if (fuenteSFX == null)
        {
            fuenteSFX = gameObject.AddComponent<AudioSource>();
        }
        fuenteSFX.loop = false;
        fuenteSFX.playOnAwake = false;
        fuenteSFX.volume = volumenSFX;
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        string nombre = escena.name.ToLower();

        if (nombre.Contains("minijuego") && musicaMinijuego != null)
        {
            ReproducirMusica(musicaMinijuego);
        }
        else if ((nombre.Contains("juego") || nombre.Contains("tutorial")) && musicaGameplay != null)
        {
            ReproducirMusica(musicaGameplay);
        }
        else if (musicaMenus != null)
        {
            ReproducirMusica(musicaMenus);
        }
    }

    public void ReproducirMusica(AudioClip clip)
    {
        if (clip == null || fuenteMusica == null) return;
        if (fuenteMusica.clip == clip && fuenteMusica.isPlaying) return;

        fuenteMusica.clip = clip;
        fuenteMusica.volume = volumenMusica;
        fuenteMusica.Play();
    }

    public void ReproducirSFX(AudioClip clip, float escalaVolumen = 1f)
    {
        if (clip == null || fuenteSFX == null) return;
        fuenteSFX.PlayOneShot(clip, volumenSFX * escalaVolumen);
    }

    public void ReproducirMonedas()
    {
        ReproducirSFX(sfxRecibirMonedas);
    }

    public void ReproducirPocionPreparada()
    {
        ReproducirSFX(sfxPocionPreparada);
    }

    public void ReproducirFinNivel(bool victoria)
    {
        ReproducirSFX(victoria ? sfxVictoriaNivel : sfxDerrotaNivel);
    }

    public void ReproducirClickBoton()
    {
        ReproducirSFX(sfxBotonClick, 0.7f);
    }

    public void EstablecerVolumenMusica(float nuevoVolumen)
    {
        volumenMusica = Mathf.Clamp01(nuevoVolumen);
        if (fuenteMusica != null)
            fuenteMusica.volume = volumenMusica;
    }

    public void EstablecerVolumenSFX(float nuevoVolumen)
    {
        volumenSFX = Mathf.Clamp01(nuevoVolumen);
        if (fuenteSFX != null)
            fuenteSFX.volume = volumenSFX;
    }
}