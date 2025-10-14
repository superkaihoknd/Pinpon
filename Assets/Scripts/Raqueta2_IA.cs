using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Raqueta2_IA : MonoBehaviour
{
    public float speedMove;
    public GameObject ball;

    private void FixedUpdate()
    {
        if (Mathf.Abs(this.transform.position.y - ball.transform.position.y) > 50)
        {
            //Mover Raqueta Guardar lugar
            if (transform.position.y < ball.transform.position.y)
            {
                GetComponent<Rigidbody2D>().velocity = new Vector2(0, 1) * speedMove;
            }
            else
            {
                GetComponent<Rigidbody2D>().velocity = new Vector2(0, -1) * speedMove;

            }
        }
        else
        {
            //No mover raqueta

            GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);

        }
    }

}
