using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;
    private AudioSource audioSource;

    [Header("Allowed Scenes")]
    public string[] allowedScenes;  

    void Awake()
    {
      
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>(); 
        }
        else
        {
            Destroy(gameObject); 
        }
    }

    void Start()
    {
     
        CheckMusicForScene();
    }

    void OnLevelWasLoaded(int level)
    {
       
        CheckMusicForScene();
    }

    private void CheckMusicForScene()
    {
     
        if (audioSource != null)
        {
            string currentScene = SceneManager.GetActiveScene().name;

            bool isAllowed = false;

          
            foreach (var scene in allowedScenes)
            {
                if (currentScene == scene)
                {
                    isAllowed = true;
                    break;
                }
            }


            if (isAllowed)
            {
                if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }
            }
            else
            {
                if (audioSource.isPlaying)
                {
                    audioSource.Stop();
                }
            }
        }
    }
}