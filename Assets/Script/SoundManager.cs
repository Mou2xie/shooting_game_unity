using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;  // for sound effects
    public AudioSource musicSource; // for background music

    [Header("Sound Effects")]
    public AudioClip playerShoot;
    public AudioClip enemyHit;
    public AudioClip playerHit;
    public AudioClip gameOver;

    [Header("Music")]
    public AudioClip bgMusic;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // Ensure AudioSources are set up
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
            }
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }

    public void PlayGameMusic()
    {
        if (bgMusic == null)
        {
            bgMusic = Resources.Load<AudioClip>("bg_soundtrack");
        }

        if (bgMusic != null && musicSource != null)
        {
            if (musicSource.clip != bgMusic)
            {
                musicSource.clip = bgMusic;
                musicSource.Play();
            }
            else if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }
}
