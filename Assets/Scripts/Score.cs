using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class Score : MonoBehaviour
{
    private int score1 = 0;
    private int scoreIa = 0;

    public GameObject txtUsuario ;
    public GameObject txtIA ;

    public int gol; 

    void Update()
    {
        if(this.score1 >= gol || this.scoreIa >= gol)
        {
            SceneManager.LoadScene("Game_Over");
        }

    }

    private void FixedUpdate()
    {
        Text etiquetaP1 = this.txtUsuario.GetComponent<Text>();
        etiquetaP1.text = this.score1.ToString();
        Text etiquetaP2 = this.txtIA.GetComponent<Text>();
        etiquetaP2.text = this.scoreIa.ToString();
    }

    public void Gol1()
    {
        this.score1++;
    }
    
    public void Gol2()
    {
        this.scoreIa++;
    }

}
