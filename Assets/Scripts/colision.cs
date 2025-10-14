using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class NewBehaviourScript : MonoBehaviour
{
    public Move_Ball moveBall;
    public Score score;
    public void reboteWithRaqueta(Collision2D c)
    {
        Vector3 posicionPelota = this.transform.position;
        Vector3 posicionRaqueta = c.gameObject.transform.position;
        float alturaRaqueta = c.collider.bounds.size.y;
        float x; 
        if(c.gameObject.name == "raqueta_Usuario")
        {
            x = 1; 

        }
        else
        {
            x = -1;
        }

        float y = (posicionPelota.y - posicionRaqueta.y) / alturaRaqueta;

        this.moveBall.AumentarCount();
        this.moveBall.MoveBall(new Vector2(x,y));
        

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.name == "raqueta_Usuario" || collision.gameObject.name=="raqueta_IA")
        {
            this.reboteWithRaqueta(collision);

        }
        else if( collision.gameObject.name=="Walk_Left")
        {
            this.score.Gol2();
            StartCoroutine(this.moveBall.StarBall(true));

        }
        else if ( collision.gameObject.name=="Walk_Rigth")
        {
            this.score.Gol1();
            StartCoroutine(this.moveBall.StarBall(false));
        }
    }


}
