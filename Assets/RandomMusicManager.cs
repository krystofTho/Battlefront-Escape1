using UnityEngine;

public class RandomMusicManager : MonoBehaviour
{
    private AudioSource audioSource;
    private bool isPlaying = false;
    private float musicPosition = 0f; // Promìnná pro uložení pozice hudby

    [Header("Music Clips")]
    public AudioClip[] musicClips;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        PlayRandomMusic();
    }

    void Update()
    {
        // Zastavení hudby pøi pauze
        if (Time.timeScale == 0f && audioSource.isPlaying)
        {
            audioSource.Pause(); // Pozastaví hudbu
            musicPosition = audioSource.time; // Uloží aktuální pozici hudby
            isPlaying = false;
        }
        // Pokraèování hudby, když hra bìží
        else if (Time.timeScale > 0f && !audioSource.isPlaying && !isPlaying)
        {
            PlayRandomMusic(); // Spustí hudbu
        }
    }

    private void PlayRandomMusic()
    {
        // Pokud jsou hudební klipy k dispozici, vybere náhodný a pøehraje
        if (musicClips.Length > 0 && !isPlaying)
        {
            int randomIndex = Random.Range(0, musicClips.Length);
            audioSource.clip = musicClips[randomIndex];
            audioSource.time = musicPosition; // Obnoví pozici hudby na tu, kde byla pozastavena
            audioSource.Play();
            isPlaying = true;
        }
    }

    // Funkce pro zastavení hudby
    public void StopMusic()
    {
        audioSource.Stop();
        isPlaying = false;
    }

    // Funkce pro restart hudby (napø. pøi "Play Again")
    public void RestartMusic()
    {
        if (!audioSource.isPlaying)
        {
            musicPosition = 0f; // Pøi restartu hudby nastavíme pozici na zaèátek
            PlayRandomMusic();
        }
    }
}