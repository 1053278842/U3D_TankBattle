using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour {
    //属性
    public float moveSpeed = 3f;
    private Vector3 bullectEulerAngles; //欧拉角定义
    public  float timevalsx = 0.75f;
    private  float timeval= 0.75f;//计时器发射CD
    

    private bool isDefended=true;//无敌判断
    private float defendTimeval=3f;//无敌持续时间

    //引用
    private SpriteRenderer sr;// 引用网格显示
    public Sprite[] tankSprite;//挂载坦克方向图{数列}（上右下左）

    public GameObject explosionPrefab;//挂载爆炸特效
    public GameObject bullectPrefab; //挂载子弹生成
    public GameObject defendEffectPrefab;//引用保护特效
    public AudioSource Ar;//挂载Audio Source组件
    public AudioClip[] MoveAudio;//移动音效；
    public AudioClip GetAwake;

    public GameObject tank1;
    public GameObject tank2;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }


	// Use this for initialization
	void Start () {
		
	}

    void Update() {
        //无敌保护
        if (isDefended)
        {
            defendTimeval =defendTimeval- Time.deltaTime;
            defendEffectPrefab.SetActive(true);//控制显示
            if (defendTimeval<0f)
            {
                defendTimeval = 3f;
                isDefended = false;
                defendEffectPrefab.SetActive(false);
            }
          
        }
    }
	// Update is called once per frame
	void FixedUpdate () {
        if (PlayerManager.Instance.Notwin==true)
        {
            return;
        }
        move();
        if (timeval<0f)
        {
            attack();
        }
        else
        {
            timeval -= Time.fixedDeltaTime;
        }
        
    }


    private void attack()//tanks攻击(实例化子弹+清空子弹CD)
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //子弹旋转的角度是坦克角度加上子弹应该转向的角度；↓欧拉角 to 四元数↓
            Instantiate(bullectPrefab, transform.position, Quaternion.Euler(transform.eulerAngles+bullectEulerAngles));//instantiate 实例化对象（bullect子弹）
            timeval = timevalsx;   //攻击清空CD
        }
    }

    private void move()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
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


        if (h == 0 && v == 0)//封装自Mathf中的abs函数，同时满足两种
        {
            Ar.clip = MoveAudio[0];
            if (!Ar.isPlaying)
            {
                Ar.Play();
            }
        }
        else
        {
            Ar.clip = MoveAudio[1];
            if (!Ar.isPlaying)
            {
                Ar.Play();
            }
        }


        if (v != 0) //优先级设置，Y轴有限于X轴
        {
            return;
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
            bullectEulerAngles = new Vector3(0,0, -90);
        }
       
    }//player移动方法

    private void DiePlayer() {
        if (isDefended)
        {
            return;//无敌保护
        }
        PlayerManager.Instance.isDead = true;
        //产生爆炸特效
        Instantiate(explosionPrefab, transform.position, transform.rotation);
        //DIE
        Destroy(gameObject);//销毁
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        switch (collision.gameObject.tag)
        {
            case "AllDie":
                Enemy.alldie = true;
                Invoke("ReAllDie", 0.5f);
                Destroy(collision.gameObject);
                AudioSource.PlayClipAtPoint(GetAwake, transform.position);
                break;
            case "TimeStop":
                Enemy.TimeStop = true;
                Destroy(collision.gameObject);
                AudioSource.PlayClipAtPoint(GetAwake, transform.position);
                break;
            case "BullectSpeedAdd":
                AudioSource.PlayClipAtPoint(GetAwake, transform.position);
                if (timevalsx <= 0.2)
                {
                    return;
                }
                Destroy(collision.gameObject);
                timevalsx = timevalsx * 0.75f;
                break;
            case "无敌":
                Destroy(collision.gameObject);
                AudioSource.PlayClipAtPoint(GetAwake, transform.position);
                isDefended = true;
                defendTimeval = 5f;
                break;
                
        }
        
    }
    private void ReAllDie()
    {
        Enemy.alldie = false;
    }
}

