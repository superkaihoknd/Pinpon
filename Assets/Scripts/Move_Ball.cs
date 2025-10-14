using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move_Ball : MonoBehaviour
{
    //variables que recibe la pelota
    public float speedMov;

    public float speedMove_Acelerada;

    public float speed_limit;
    public int count = 0 ;

    public void  MoveBall(Vector2 dir)
    {
        dir = dir.normalized;
        float speed = this.speedMov + this.count * speedMove_Acelerada;

        Rigidbody2D rigiBody2d = this.gameObject.GetComponent<Rigidbody2D>();

        rigiBody2d.velocity = dir * speed;
    }
    //Corutina
    public IEnumerator StarBall(bool startPlayer = true)
    {
        this.posisionBall(startPlayer);
        //Resetear count
        this.count = 0;

        yield return new WaitForSeconds(2);
        if(startPlayer == true )
        {
            this.MoveBall(new Vector2(-1, 0));
        }
        else
        {
            this.MoveBall(new Vector2(1, 0));
        }
    }

    public void AumentarCount()
    {
        if(this.count* this.speedMove_Acelerada <= this.speed_limit)
        {
            this.count++;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(this.StarBall());
    }
     
    public void posisionBall(bool player1 )
    {

        this.GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);

        if(player1)
        {
            this.gameObject.transform.localPosition = new Vector3(-100, 0, 0);

        }
        else
        {
            this.gameObject.transform.localPosition = new Vector3(100, 0, 0);
        }
        

    }


    
}
