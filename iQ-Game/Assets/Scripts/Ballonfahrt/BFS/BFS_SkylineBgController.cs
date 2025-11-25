public class BFS_SkylineBgController : BFS_Element
{
    public int Bg_Mission_Num = 0;


    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    public void BFS_SkylineBgController_Update(int Current_Mission_Num)
    {
        if (Current_Mission_Num < 9)
        {
            if (Bg_Mission_Num >= Current_Mission_Num && Bg_Mission_Num <= Current_Mission_Num + 2)
            {
                this.gameObject.SetActive(true);
            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }
        else
        {
            if (Bg_Mission_Num >= 9)
            {
                this.gameObject.SetActive(true);
            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }



    }
}
