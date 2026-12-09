using UnityEngine;
using UnityEngine.SceneManagement;

public class MedalMenuController : MonoBehaviour
{

    private void Start()
    {
        SceneManager.SetActiveScene(SceneManager.GetSceneByName("leveTutorial"));
    }
    public void Continuar()
    {
        // nombre de la sigueinte escena
        SceneManager.LoadScene("Level2");
    }
    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu Principal");
    }
}
