using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public TMP_Text TextoZanahorias;
    public TMP_Text TextoVidas;

    public int vidasIniciales = 2;
    private int zanahorias;
    private int vidas;

    void Start()
    {
        zanahorias = 0;
        vidas = 2;

        ActualizarUI();
    }

    void ActualizarUI()
    {
        TextoVidas.text = vidas.ToString();
        TextoZanahorias.text = zanahorias.ToString();

    }
    void Update()
    {
        ActualizarUI();
    }


    public int GetVidas() 
    {
        return vidas;
    }
    public void SumarZanahoria()
    { 
        zanahorias ++;
        ActualizarUI();
    }

    public void SumarVida()
    {
        vidas ++;
        ActualizarUI();
    }

    public void RestarVida()
    {
        vidas --;
        ActualizarUI();

        if (vidas == 0)
        {
            SceneManager.LoadScene(1);
        }
    }
}
