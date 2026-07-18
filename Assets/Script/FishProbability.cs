using TMPro;
using UnityEngine;

public class FishProbability : MonoBehaviour
{
    public int CommonFish;
    public int RareFish;
    public int EpicFish;
    public int MythicalFIsh;
    public int LegendaryFish;

    public GameObject FishReceived;
    public SunAndTime ScriptSlot;

    public int check = 0;

    public float Clear = 0;
    public float Cloudy = 0;
    public float Rain = 0;
    public float Wind = 0;
    public float Storm = 0;


    public float successRate = 0.05f;
    void Start()
    {

    }


    void Update()
    {
        StartDetector();
        if (ScriptSlot != null)
        {
            Clear = ScriptSlot.Clear;
            Cloudy = ScriptSlot.Cloudy;
            Rain = ScriptSlot.Rain;
            Wind = ScriptSlot.Wind;
            Storm = ScriptSlot.Storm;
        }
    }


    public void StartDetector()
    {
        float rr = Random.value;
        float aa = Random.value;
        if (FishReceived.activeSelf)
        {
            if (check == 0)
            {

            if (Clear == 1)
            {
                if (rr > 0f && rr < 0.375f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small CommonFish");
                    }
                    else if(aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium CommonFish");
                    }
                    else if(aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large CommonFish");
                    }
                }
                if (rr > 0.375f && rr < 0.6666666666666667f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small RareFish;");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium RareFish;");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large RareFish;");
                    }
                }
                else if (rr > 0.6666666666666667f && rr < 0.875f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small EpicFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium EpicFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large EpicFish");
                    }
                }
                else if(rr > 0.875f && rr < 1f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small MythicalFIsh");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium MythicalFIsh");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large MythicalFIsh");
                    }
                }
            }
            else if (Cloudy == 1)
            {
                if (rr > 0f && rr < 0.375f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small CommonFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium CommonFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large CommonFish");
                    }
                }
                else if(rr > 0.375f && rr < 0.6666666666666667f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small RareFish;");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium RareFish;");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large RareFish;");
                    }
                }
                else if(rr > 0.6666666666666667f && rr < 0.875f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small EpicFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium EpicFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large EpicFish");
                    }
                }
                else if(rr > 0.875f && rr < 1f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small MythicalFIsh");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium MythicalFIsh");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large MythicalFIsh");
                    }
                }
            }
            else if (Rain == 1)
            {
                if (rr > 0f && rr < 0.375f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small CommonFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium CommonFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large CommonFish");
                    }
                }
                else if(rr > 0.375f && rr < 0.6666666666666667f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small RareFish;");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium RareFish;");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large RareFish;");
                    }
                }
                else if(rr > 0.6666666666666667f && rr < 0.875f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small EpicFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium EpicFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large EpicFish");
                    }
                }
                else if(rr > 0.875f && rr < 1f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small MythicalFIsh");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium MythicalFIsh");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large MythicalFIsh");
                    }
                }
            }
            else if (Wind == 1)
            {
                if (rr > 0f && rr < 0.4090909090909091f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small CommonFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium CommonFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large CommonFish");
                    }
                }
                else if(rr > 0.4090909090909091f && rr < 0.7272727272727273f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small RareFish;");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium RareFish;");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large RareFish;");
                    }
                }
                else if(rr > 0.7272727272727273f && rr < 0.9545454545454546f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small EpicFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium EpicFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large EpicFish");
                    }
                }
                else if(rr > 0.9545454545454546f && rr < 1f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small LegendaryFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium LegendaryFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large LegendaryFish");
                    }
                }
            }
            else if (Storm == 1)
            {
                if (rr > 0f && rr < 0.5294117647058824f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small CommonFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium CommonFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large CommonFish");
                    }
                }
                else if(rr > 0.5294117647058824f && rr < 0.9411764705882353f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small RareFish;");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium RareFish;");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large RareFish;");
                    }
                }
                else if(rr > 0.9411764705882353f && rr < 1f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                        Debug.Log("Small LegendaryFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                        Debug.Log("Medium LegendaryFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                        Debug.Log("Large LegendaryFish");
                    }
                }
            }
            }
        }
        else
        {
            check = 0;
        }
    }
}
