using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Born : MonoBehaviour {
    public GameObject[] enemyPrefablist;//敌人列表
    public GameObject playerPrefab;

    public bool createPlayer;
	// Use this for initialization
	void Start () {
        Invoke("BornTank", 1f);//延迟调用
        Destroy(gameObject,1f);//延迟销毁
	}
	
	// Update is called once per frame
	void Update () {
		
	}
    private void BornTank()
    {
        if (createPlayer)
        {
            Instantiate(playerPrefab, transform.position, Quaternion.identity);
        }
        
        else
        {
            int num=Random.Range(0,3);
            Instantiate(enemyPrefablist[num], transform.position, Quaternion.identity);
        }
    }
}
