using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IeeSole 
{
    public string name;
    public string mac;
    public bool selected;
    public FootSide side;

    public IeeSole(string name, string mac, bool selected, FootSide side)
    {
        this.name = name ?? throw new ArgumentNullException(nameof(name));
        this.mac = mac ?? throw new ArgumentNullException(nameof(mac));
        this.selected = selected;
        this.side = side;
    }

    public int GetSideValue()
    {
        switch (side)
        {
            case FootSide.LEFT:
                return 0;
            case FootSide.RIGHT:
                return 1;
            default: return 9;
        }
    }
}
