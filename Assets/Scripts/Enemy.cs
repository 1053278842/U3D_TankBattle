using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    //属性
    public float moveSpeed = 3f;
    private Vector3 bullectEulerAngles; //欧拉角定义
    private float attackcd=0f;//计时器发射CD
    private float timevalChangeDirection=0f;//计时器方向自动
    private float h=0f;
    private float v=0f;

    public static bool TimeStop;
    private float TimeS=0f;
    public static bool alldie;
    //private bool isDefended = true;//无敌判断
    //private float defendTimeval = 3f;//无敌持续时间

    //引用
    private SpriteRenderer sr;// 引用网格显示
    public Sprite[] tankSprite;//挂载坦克方向图{数列}
    public GameObject explosionPrefab;//挂载爆炸特效
    public GameObject bullectPrefab; //挂载子弹生成
    


    //public GameObject defendEffectPrefab;//引用保护特效
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }


    // Use this for initialization
    void Start()
    {

    }

    void Update()
    {
        if (TimeStop)
        {
            if (TimeS>=5f)
            {
                TimeS = 0f;
                
                TimeStop = false;
            }
            else
            {
                TimeS += Time.deltaTime;
            }
        }
        if (alldie)
        {
            Die();
        }
    }
 

    void FixedUpdate()
    {
        if (!TimeStop)
        {
            move();
            //攻击间隔
            if (attackcd > 3f)
            {
                attack();
            }
            else
            {
                attackcd = attackcd + Time.fixedDeltaTime;
            }
        }
        
    }


    private void attack()//tanks攻击(实例化子弹+清空子弹CD)
    {
        attackcd = 0f;   //攻击清空CD
        Instantiate(bullectPrefab, transform.position, Quaternion.Euler(transform.eulerAngles + bullectEulerAngles));//instantiate 实例化对象（bullect子弹）
        
    }

    private void move()
    {
        if (timevalChangeDirection>=2f)
        {
            timevalChangeDirection = 0f;
            int num = Random.Range(0, 8);
            if (num>=5)
            {
                v = -1f;
                h = 0f;

            }
            else if (num==0)//小概率往后走
            {
                v = 1f;
                h = 0f;
            }
            else if (num<=2 && num>0)
            {
                v = 0f;
                h = 1f;
            }
            else if (num>2 && num<=4)
            {
                h = -1f;
                v = 0f;
            }
        }
        else
        {
            timevalChangeDirection += Time.fixedDeltaTime;
        }
        ////老家（0，-8）
        //float x = transform.position.x;
        //float y = transform.position.y;
        ////if (x==0)
        ////{
        ////    v = -1f;
        ////    h = 0f;
        ////}
        //if (y==-8)
        //{
        //    v = 0f;
        //    if (x>0)
        //    {
        //        h = -1f;
        //    }
        //    else
        //    {
        //        h = 1f;
        //    }
           
        //}




        transform.Translate(Vector3.up * v * Time.fixedDeltaTime * moveSpeed, Space.World);
        if (v < 0)
        {
            sr.sprite = tankSprite[2];
            bullectEulerAngles = new Vector3(0, 0, -180);
        }
        else if (v > 0)
        {
            sr.sprite = tankSprite[0];
            bullectEulerAngles = new Vector3(0, 0, 0);
        }

        transform.Translate(Vector3.right * h * Time.fixedDeltaTime * moveSpeed, Space.World);
        if (h < 0)
        {
            sr.sprite = tankSprite[3];
            bullectEulerAngles = new Vector3(0, 0, 90);
        }
        else if (h > 0)
        {
            sr.sprite = tankSprite[1];
            bullectEulerAngles = new Vector3(0, 0, -90);
        }
    }//player移动方法

    private void Die()
    {
        //if (isDefended)
        //{
        //    return;//无敌保护
        //}
        ////产生爆炸特效
        Instantiate(explosionPrefab, transform.position, transform.rotation);
        //DIE
        Destroy(gameObject);//销毁
        PlayerManager.Instance.PlayerScore++;
    }
    //坦克想触碰时，转向
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            timevalChangeDirection = 2f;
        }
    }

}

