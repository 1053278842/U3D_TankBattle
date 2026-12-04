using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullect : MonoBehaviour {
    public static float moveSpeed = 10f;
    public bool isPlayerBullect;

    
    // Use this for initialization
   
    //引用
    public AudioClip hitBarriar;

    

    void Start () {
       
	}
	
	// Update is called once per frame
	void Update () {
        transform.Translate(transform.up * Time.deltaTime * moveSpeed,Space.World);
	}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        switch (collision.tag)
        {
            case "Tank":
                if (!isPlayerBullect)
                {
                    collision.SendMessage("DiePlayer");
                    Destroy(gameObject);
                 
                }

                break;
            case "wall":
                Destroy(collision.gameObject);
                Destroy(gameObject);
                if (isPlayerBullect)
                {
                    AudioSource.PlayClipAtPoint(hitBarriar, transform.position);
                }
                break;
            case "Barriar":
                if (isPlayerBullect)
                {
                    AudioSource.PlayClipAtPoint(hitBarriar, transform.position);
                }
                Destroy(gameObject);
                break;
            case "Heart":
                Destroy(gameObject);
                collision.SendMessage("Die");
                PlayerManager.Instance.Notwin = true;
                PlayerManager.Instance.liftvalue = 0;
               
                break;
            case "Enemy":
                if (isPlayerBullect)
                {
                    collision.SendMessage("Die");
                    Destroy(gameObject);

                }             
                break;

        }
    }
}
