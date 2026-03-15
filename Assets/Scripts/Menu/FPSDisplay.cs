using UnityEngine;

public class FPSDisplay : MonoBehaviour
{
    private float deltaTime = 0.0f;

    
    void Update()
    {
        
        if (Time.timeScale != 0)
        {
            deltaTime += (Time.deltaTime - deltaTime) * 0.1f;
        }
    }

    
    void OnGUI()
    {
        
        if (Time.timeScale != 0)
        {
            float fps = 1.0f / deltaTime;

            
            GUIStyle style = new GUIStyle();
            style.fontSize = 30; 
            style.normal.textColor = Color.white; 

            
            GUI.Label(new Rect(10, 10, 200, 50), "FPS: " + Mathf.Ceil(fps), style);
        }
    }
}
