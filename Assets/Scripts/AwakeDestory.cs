using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AwakeDestory : MonoBehaviour {
    private float num;
    private SpriteRenderer sr;
	// Use this for initialization

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }
	void Start () {
        Destroy(gameObject, 15f);
    }
	
	// Update is called once per frame
	void Update () {
        num += 1*Time.deltaTime;
        if (num>=10)
        {
            if (num%1>0.5f)
            {
                sr.enabled = true;
            }
            else
            {
                sr.enabled = false;
            }
        }
	}
}
