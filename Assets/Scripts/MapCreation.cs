using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapCreation : MonoBehaviour {
    //地图是20*16规格

    //存放随机产生的位置
    private List<Vector3> itemPositionList = new List<Vector3>();


    public GameObject[] item;//引用地图组件

    //0 home;   1.wall 2、障碍 3、出生效果 4、water 5、grass 6、空气墙 7、时停  8、AllDead 9、无敌 10、BullectSpeed++

    private void Awake()
    {
        Createmap();
    }

    // Update is called once per frame

    private void Createmap()
    {
            //老家
            CreateItem(item[0], new Vector3(0, -8, 0), Quaternion.identity);//无旋转
                                                                            //围住老家的墙
            CreateItem(item[1], new Vector3(-1, -8, 0), Quaternion.identity);
            CreateItem(item[1], new Vector3(1, -8, 0), Quaternion.identity);
            for (int i = -1; i <= 1; i++)
            {
                CreateItem(item[1], new Vector3(i, -7, 0), Quaternion.identity);
            }
            //外围的透明墙
            for (int x = -10; x < 11; x++)
            {
                CreateItem(item[6], new Vector3(x, -9, 0), Quaternion.identity);
                CreateItem(item[6], new Vector3(x, 9, 0), Quaternion.identity);
            }
            for (int y = -9; y < 10; y++)
            {
                CreateItem(item[6], new Vector3(-11, y, 0), Quaternion.identity);
                CreateItem(item[6], new Vector3(11, y, 0), Quaternion.identity);
            }
            //实例化map
            for (int i = 0; i < 40; i++)
            {
                CreateItem(item[1], CreateRandomPosition(), Quaternion.identity);
            }//wall
            for (int i = 0; i < 25; i++)
            {
                CreateItem(item[2], CreateRandomPosition(), Quaternion.identity);
            }//Barriar
            for (int i = 0; i < 25; i++)
            {
                CreateItem(item[4], CreateRandomPosition(), Quaternion.identity);
            }//River
            for (int i = 0; i < 30; i++)
            {
                CreateItem(item[5], CreateRandomPosition(), Quaternion.identity);
            }//Grass
             //初始化玩家
            GameObject go = Instantiate(item[3], new Vector3(-2, -8, 0), Quaternion.identity);
            go.GetComponent<Born>().createPlayer = true;

            //产生敌人
            CreateItem(item[3], new Vector3(-10, 8, 0), Quaternion.identity);
            CreateItem(item[3], new Vector3(10, 8, 0), Quaternion.identity);
            CreateItem(item[3], new Vector3(0, 8, 0), Quaternion.identity);
            InvokeRepeating("CreatEnemy", 4f, 5f);

            // 产生奖励
            InvokeRepeating("CreateAward", 5f, 10f);
           

    }
    private void CreateAward()
    {
        int i = Random.Range(7, 11);
        //
        CreateItem(item[i], CreateRandomPosition(), Quaternion.identity);
        //Destroy(item[i], 3f);
    }//自动生成奖励
    private void AwardFlicker()
    {
        
    }
    void Update()
    {

    }

    private void CreateItem(GameObject creatGameObject, Vector3 CreatePosition, Quaternion CreateRotation)//设置父级
    {
        GameObject itemgo = Instantiate(creatGameObject, CreatePosition, CreateRotation);
        itemgo.transform.SetParent(gameObject.transform);//设置父级
        itemPositionList.Add(CreatePosition);
    }

    //返回一个不重复的位置坐标
    private Vector3 CreateRandomPosition()
    {
        //不产生X=-10，10&&Y=-8 Y=8的地图
        while (true)
        {
            Vector3 createPosition = new Vector3(Random.Range(-9, 10), Random.Range(-7, 8), 0);
            if (!HasThePosition(createPosition))
            {
                return createPosition;
            }
        }

    }

    //判断位置是否重复
    private bool HasThePosition(Vector3 CreatPos)
    {
        for (int i = 0; i < itemPositionList.Count; i++)//根据元素的个数进行循环；
        {
            if (CreatPos == itemPositionList[i])//第I个元素
            {
                return true;
            }
        }
        return false;//不重复
    }
    //随机三个地点产生敌人
    private void CreatEnemy()
    {
        int num = Random.Range(0, 3);
        Vector3 EnemyPos = new Vector3();
        if (num==0)
        {
            EnemyPos = new Vector3(-10, 8, 0);
        }
        else if (num==1)
        {
            EnemyPos = new Vector3(0, 8, 0);
        }
        else if (num==2)
        {
            EnemyPos = new Vector3(10, 8, 0);
        }
        CreateItem(item[3], EnemyPos, Quaternion.identity);

    }
}

