using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Cinematica : MonoBehaviour
{
    public SceneLoader loader;


    public void onSiPress()
    {
        loader.LoadTransition("levelTutorial");
    }

    public void onNoPress()
    {
        loader.LoadTransition("level2");
    }

}
