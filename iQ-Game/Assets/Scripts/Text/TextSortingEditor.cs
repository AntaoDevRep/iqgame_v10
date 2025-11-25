using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextSortingEditor : MonoBehaviour
{
    [Header("A script to change the sorting layer of a text mesh")]
    public TextMesh textMesh;
    [Header("Please set the name of the sorting layer")]
    public string layerName;
    // Start is called before the first frame update
    void Start()
    {
        textMesh = this.GetComponentInChildren<TextMesh>();
        textMesh.GetComponentInChildren<MeshRenderer>().sortingLayerName = layerName;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
