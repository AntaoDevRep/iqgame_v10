using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IBleSoleListViewCallback 
{
    void OnSelectToggleStatusChanged(IeeSole sole, bool selected);
    void OnSwapSideButtonClicked(IeeSole sole);
}
