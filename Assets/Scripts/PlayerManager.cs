using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour {
    //属性
    public int liftvalue = 3;
    public int PlayerScore = 0;
    public bool isDead;
    public bool Notwin;
    

    private static PlayerManager instance;
    //引用
    public GameObject Born;
    public Text PlayerScoreText;
    public Text PlayerLiftValueText;
    public GameObject Image_Gameover;
    public static PlayerManager Instance
    {
        get
        {
            return instance;
        }
        set
        {
           instance = value;
        }
    }

    private void Awake() {
        Instance = this;
    }

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
        if (Notwin == true)
        {
            Image_Gameover.SetActive(true);
            Invoke("BackMainMenu", 3);
            return;
        }
        if (isDead)
        {
            Recover();
        }
        PlayerScoreText.text = PlayerScore.ToString();
        PlayerLiftValueText.text = liftvalue.ToString();

	}

    //复活方法
    private void Recover() {
        if (liftvalue<=0)
        {
            //失败
            Notwin = true;
            
        }
        else
        {
            liftvalue--;
            GameObject go = Instantiate(Born, new Vector3(-2, -8, 0), Quaternion.identity);
            go.GetComponent<Born>().createPlayer = true;
            isDead = false;
        }
        
    }
    private void BackMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
