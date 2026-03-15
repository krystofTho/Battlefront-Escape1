using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class bl_FramesPerSecondsPro : MonoBehaviour
{
    [SerializeField]
    private Text FPSText = null;
    private static bl_FramesPerSecondsPro instance;
    float deltaTime = 0.0f;
    private const float maxFPS = 500.0f; 

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (FPSText == null)
            return;

        deltaTime += (Time.deltaTime - deltaTime) * 0.1f;
        float msec = deltaTime * 1000.0f;
        float fps = Mathf.Min(1.0f / deltaTime, maxFPS);  // Omezíme FPS na maximálně 500
        string text = string.Format("{0:0.0} ms ({1:0.} FPS)", msec, fps);
        FPSText.text = text.ToUpper();
    }

  
    public static void SetFPSVisibility(bool visible)
    {
       
        if (instance != null && instance.FPSText != null)
        {
            instance.FPSText.gameObject.SetActive(visible); 
        }
    }
}