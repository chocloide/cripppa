using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{

    public void ReintentarNivel(){
            SceneManager.LoadScene("level2");
        
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu Principal");
        
    }
}