using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour{
    public static SceneLoader instance { get; private set; }

    public Animation transition;
    public float transitionTime = 1f;

    public void LoadTransition(string levelName)
    {
        StartCoroutine(LoadScene(levelName));
    }

    IEnumerator LoadScene(string levelName)
    {
        transition.Play();
        yield return new WaitForSeconds(transitionTime);
        SceneManager.LoadScene(levelName);

    }
}
