using System;
using UnityEngine;

public class BFS_Eventer : BFS_Element
{
    private void Start()
    {

    }

    public void Tutorial_Skip_Btn_Eventer()
    {
        BfsApp.View.EnablePracticePanel();
    }

    public void Practice_Skip_Btn_Eventer()
    {
        BfsApp.View.EnableChooseFootPanel();
    }


}
