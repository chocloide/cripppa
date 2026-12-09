using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreenController : MonoBehaviour
{
    private void Start()
    {
        SceneManager.SetActiveScene(SceneManager.GetSceneByName("leveTutorial"));
    }
    // ir al menú principal
    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu Principal");
    }
}