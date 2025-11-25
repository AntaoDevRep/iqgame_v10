using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DifficultyLevelIndicator : MonoBehaviour
{
    public GameObject[] Difficultylevels;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// show different number of color filled circles to indicate the current difficulty level 
    /// </summary>
    /// <param name="level"></param>
    public void UpdateDifficultylevel(int level)
    {
        if (Difficultylevels.Length == 3)
        {
            switch (level)
            {
                case -1:
                    Difficultylevels[0].gameObject.SetActive(true);
                    Difficultylevels[1].gameObject.SetActive(false);
                    Difficultylevels[2].gameObject.SetActive(false);
                    break;
                case 0:
                    Difficultylevels[0].gameObject.SetActive(true);
                    Difficultylevels[1].gameObject.SetActive(true);
                    Difficultylevels[2].gameObject.SetActive(false);
                    break;
                case 1:
                    Difficultylevels[0].gameObject.SetActive(true);
                    Difficultylevels[1].gameObject.SetActive(true);
                    Difficultylevels[2].gameObject.SetActive(true);
                    break;
                default:
                    Debug.LogError(this.gameObject.name + ":UpdateDifficultylevel: " + "Unsupported difficulty level" + level);
                    break;
            }
        } else if (Difficultylevels.Length == 5)
        {
            switch (level)
            {
                case -2:
                    Difficultylevels[0].gameObject.SetActive(true);
                    Difficultylevels[1].gameObject.SetActive(false);
                    Difficultylevels[2].gameObject.SetActive(false);
                    Difficultylevels[3].gameObject.SetActive(false);
                    Difficultylevels[4].gameObject.SetActive(false);
                    break;
                case -1:
                    Difficultylevels[0].gameObject.SetActive(true);
                    Difficultylevels[1].gameObject.SetActive(true);
                    Difficultylevels[2].gameObject.SetActive(false);
                    Difficultylevels[3].gameObject.SetActive(false);
                    Difficultylevels[4].gameObject.SetActive(false);
                    break;
                case 0:
                    Difficultylevels[0].gameObject.SetActive(true);
                    Difficultylevels[1].gameObject.SetActive(true);
                    Difficultylevels[2].gameObject.SetActive(true);
                    Difficultylevels[3].gameObject.SetActive(false);
                    Difficultylevels[4].gameObject.SetActive(false);
                    break;
                case 1:
                    Difficultylevels[0].gameObject.SetActive(true);
                    Difficultylevels[1].gameObject.SetActive(true);
                    Difficultylevels[2].gameObject.SetActive(true);
                    Difficultylevels[3].gameObject.SetActive(true);
                    Difficultylevels[4].gameObject.SetActive(false);
                    break;
                case 2:
                    Difficultylevels[0].gameObject.SetActive(true);
                    Difficultylevels[1].gameObject.SetActive(true);
                    Difficultylevels[2].gameObject.SetActive(true);
                    Difficultylevels[3].gameObject.SetActive(true);
                    Difficultylevels[4].gameObject.SetActive(true);
                    break;
                default:
                    Debug.LogError(this.gameObject.name + ":UpdateDifficultylevel: " + "Unsupported difficulty level" + level);
                    break;
            }

        }
        else if (Difficultylevels.Length == 0)
        {
            Debug.LogError(this.gameObject.name + ":UpdateDifficultylevel: " + "No element was attached to the DifficultyLevelIndicator" + level);
        }
        else
        {
            Debug.LogError(this.gameObject.name + ":UpdateDifficultylevel: " + "Unsupported length of difficulty levels" + Difficultylevels.Length);
        }
    }
}
