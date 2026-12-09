using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destrutor : MonoBehaviour
{
    public float timeSpawn = 0;
    public float timeAlive = 0;

    public SceneLoader loader;

    CanvasGroup group;

    // Start is called before the first frame update
    void Start()
    {
        group = GetComponent<CanvasGroup>();
        Invoke("Visible", timeSpawn);
        Invoke("Destruir", timeAlive);
    }

    public string level;

   void Destruir(){
        if (loader != null)
        {
            loader.LoadTransition(level);
        }
        Destroy(gameObject);
    }

    void Visible()
    {
        group.alpha = 1;
        gameObject.SetActive(true);
    }

}
