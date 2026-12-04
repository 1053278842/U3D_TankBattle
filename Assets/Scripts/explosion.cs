using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class explosion : MonoBehaviour {

	// Use this for initialization
	void Start () {
        Destroy(gameObject,0.167f);//0.167来自于Animation中exploosion动画的持续长度
        //播放完自动销毁
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
