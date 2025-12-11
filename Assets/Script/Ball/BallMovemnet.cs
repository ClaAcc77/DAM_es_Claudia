using System.Collections;
using TMPro;
using UnityEngine;

public class BallMovemnet : MonoBehaviour
{
    public Rigidbody2D BodyBall;
    public TextMeshProUGUI points2Text;
    public TextMeshProUGUI points1Text;

    float Delay;

    float random;
    int points2 = 0;
    int points1 = 0;

    public void Awake()
    {
        StartCoroutine(Wait());
        //RestartBall();
    }

    public void RestartBall()
    {
        random = Random.Range(1.1f, -1f);

        if (random > 0)
        {
            BodyBall.linearVelocityY = 0;
            BodyBall.linearVelocityX = 8f;
        }
        else if (random <= 0)
        {
            BodyBall.linearVelocityY = 0;
            BodyBall.linearVelocityX = -8f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("ExWallsLeft"))
        {

            AddPointPlayer2(1);
            StartCoroutine(Wait());
        }

        if (collision.CompareTag("ExWallsRight"))
        {
            AddPointPlayer1(1);
            StartCoroutine(Wait());
            //BodyBall.position = new Vector2(0f, 0f);
            //RestartBall();
        }
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSecondsRealtime(2);
        BodyBall.position = new Vector2(0f, 0f);
        RestartBall();
    }


    public void AddPointPlayer2(int amount)
    {
        points2 += amount;
        points2Text.text = points2.ToString();
    }

    public void AddPointPlayer1(int amount)
    {
        points1 += amount;
        points1Text.text = points1.ToString();
    }



  


}
