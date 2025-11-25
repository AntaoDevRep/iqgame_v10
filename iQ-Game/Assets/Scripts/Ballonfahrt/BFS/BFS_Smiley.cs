//using UnityEngine;

//public class BFS_Smiley : BFS_Element
//{
//    public int Belonged_MissionNum;
//    float RotatedNum_Coin = 0;

//    // Use this for initialization
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }

//    void FixUpdate()
//    {
//        CoinAutomaticRotation();
//    }

//    public void CoinAutomaticRotation()
//    {
//        if (RotatedNum_Coin > 70)
//        {
//            RotatedNum_Coin = -70;
//        }
//        else
//        {
//            RotatedNum_Coin += Time.deltaTime * 20;
//        }
//        this.transform.rotation = Quaternion.Euler(0, RotatedNum_Coin, 0);
//    }
//    public void OnCollisionEnter2D(Collision2D coll)
//    {
//        BFS_MainApp.BFS_model.BFS_Scoredata.BFS_MissionDataList[this.Belonged_MissionNum - 1].Score_iCollectSmiley_Num++;
//        BFS_MainApp.BFS_model.BFS_Scoredata.BFS_Smiley_CollectUpdate();
//        //Debug.Log("Collect a smiley belongs to mission " + this.Belonged_MissionNum);
//        Destroy(this.gameObject);
//    }
//    public void OnCollisionExit2D(Collision2D coll)
//    {

//    }

//}
