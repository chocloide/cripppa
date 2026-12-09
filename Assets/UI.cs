using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    JugadorMovimiento jugador;

    Image image;

    private void Start(){
        image = GameObject.Find("uivida").GetComponent<Image>();
        jugador = GameObject.Find("Avion").GetComponent<JugadorMovimiento>();
    }
    void Update()
    {
        image.fillAmount = jugador.naveHP / jugador.maxHp;
    }
}
