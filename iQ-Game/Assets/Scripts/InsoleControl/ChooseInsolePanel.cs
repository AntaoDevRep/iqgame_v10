using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class ChooseInsolePanel : MonoBehaviour
{

    public ToggleGroup InsolesToggleGroup;

    public Toggle currentSelection
    {
        get { return InsolesToggleGroup.ActiveToggles().FirstOrDefault(); }
    }

    public void SelectToggle(int id)
    {
        var toggles = InsolesToggleGroup.GetComponentsInChildren<Toggle>();
        toggles[id].isOn = true;
    }

    // Start is called before the first frame update
    void Start()
    {
        InsolesToggleGroup = GetComponent<ToggleGroup>();
        SelectToggle(2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
