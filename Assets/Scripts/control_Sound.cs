using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class contorl_Sound : MonoBehaviour
{
    public AudioSource sonidoRaqueta;
    public AudioSource sonidoGol;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "raqueta_Usuario" || collision.gameObject.name == "raqueta_IA")
        {
            this.sonidoRaqueta.Play();
        }
        else if (collision.gameObject.name == "Walk_Left" || collision.gameObject.name == "Walk_Rigth")
        {
            this.sonidoGol.Play();
        }
    }

}
