using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Option : MonoBehaviour {

    private int choice = 0;

    public Transform Pos1;
    public Transform Pos2;
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
        if (Input.GetKey(KeyCode.W))
        {
            choice = 1;
            transform.position = Pos1.transform.position;

        }
        else if (Input.GetKey(KeyCode.S))
        {
            choice = 2;
            transform.position = Pos2.transform.position;
        }
        if (choice==1&&Input.GetKey(KeyCode.Space))//场景调用
        {
            SceneManager.LoadScene(1);
        }
	}
}
