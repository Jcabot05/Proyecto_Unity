using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private AudioSource audioSource;
    private AudioSource backgroundMusicSource;

    private AudioClip shootSound;
    private AudioClip coinSound;
    private AudioClip deathSound;
    private AudioClip gameOverSound;
    private AudioClip backgroundMusic;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            Debug.Log("AudioSource creado automáticamente");
        }

        // Crear un segundo AudioSource para música de fondo
        backgroundMusicSource = gameObject.AddComponent<AudioSource>();
        backgroundMusicSource.loop = true;
        backgroundMusicSource.volume = 0.5f;

        LoadAudioClips();
        PlayBackgroundMusic();
    }

    void LoadAudioClips()
    {
        // Cargar desde Resources/Audio/
        shootSound = Resources.Load<AudioClip>("Audio/119060__jphilipp__arrow-shot");
        coinSound = Resources.Load<AudioClip>("Audio/456693__combine2005__pickup_coin56");
        deathSound = Resources.Load<AudioClip>("Audio/555412__tonsil5__zombie-death-1");
        gameOverSound = Resources.Load<AudioClip>("Audio/76376__deleted_user_877451__game_over");

        // Intentar cargar música de fondo (opcional)
        backgroundMusic = Resources.Load<AudioClip>("Audio/background_music");
        if (backgroundMusic == null)
        {
            Debug.LogWarning("✗ Música de fondo NO encontrada (es opcional)");
        }

        // Verificar que se cargaron correctamente
        if (shootSound != null) Debug.Log("✓ Shoot sound cargado: " + shootSound.name);
        else Debug.LogWarning("✗ Shoot sound NO encontrado");
        
        if (coinSound != null) Debug.Log("✓ Coin sound cargado: " + coinSound.name);
        else Debug.LogWarning("✗ Coin sound NO encontrado");
        
        if (deathSound != null) Debug.Log("✓ Death sound cargado: " + deathSound.name);
        else Debug.LogWarning("✗ Death sound NO encontrado");
        
        if (gameOverSound != null) Debug.Log("✓ Game Over sound cargado: " + gameOverSound.name);
        else Debug.LogWarning("✗ Game Over sound NO encontrado");

        Debug.Log("=== AudioManager inicializado correctamente ===");
    }

    void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && backgroundMusicSource != null)
        {
            backgroundMusicSource.clip = backgroundMusic;
            backgroundMusicSource.Play();
            Debug.Log("✓ Música de fondo reproduciendo");
        }
    }

    public static void StopBackgroundMusic()
    {
        if (instance != null && instance.backgroundMusicSource != null)
        {
            instance.backgroundMusicSource.Stop();
        }
    }

    public static void PauseBackgroundMusic()
    {
        if (instance != null && instance.backgroundMusicSource != null)
        {
            instance.backgroundMusicSource.Pause();
        }
    }

    public static void ResumeBackgroundMusic()
    {
        if (instance != null && instance.backgroundMusicSource != null)
        {
            instance.backgroundMusicSource.Play();
        }
    }

    public static void PlayShootSound()
    {
        if (instance != null && instance.shootSound != null)
        {
            Debug.Log("▶ Reproduciendo: Shoot sound");
            instance.audioSource.PlayOneShot(instance.shootSound);
        }
        else
        {
            Debug.LogWarning("✗ No se puede reproducir shoot sound - instance o clip nulo");
        }
    }

    public static void PlayCoinSound()
    {
        if (instance != null && instance.coinSound != null)
        {
            Debug.Log("▶ Reproduciendo: Coin sound");
            instance.audioSource.PlayOneShot(instance.coinSound);
        }
        else
        {
            Debug.LogWarning("✗ No se puede reproducir coin sound - instance o clip nulo");
        }
    }

    public static void PlayDeathSound()
    {
        if (instance != null && instance.deathSound != null)
        {
            Debug.Log("▶ Reproduciendo: Death sound");
            instance.audioSource.PlayOneShot(instance.deathSound);
        }
        else
        {
            Debug.LogWarning("✗ No se puede reproducir death sound - instance o clip nulo");
        }
    }

    public static void PlayGameOverSound()
    {
        if (instance != null && instance.gameOverSound != null)
        {
            Debug.Log("▶ Reproduciendo: Game Over sound");
            instance.audioSource.PlayOneShot(instance.gameOverSound);
        }
        else
        {
            Debug.LogWarning("✗ No se puede reproducir game over sound - instance o clip nulo");
        }
    }
}
