using TMPro;
using UnityEngine;

public class FishProbability : MonoBehaviour
{
    public TextMeshProUGUI CommonFishText;
    public TextMeshProUGUI RareFishText;
    public TextMeshProUGUI EpicFishText;
    public TextMeshProUGUI MythicalFIshText;
    public TextMeshProUGUI LegendaryFishText;

    private int SmallCommonFish = 0;
    private int MediumCommonFish = 0;
    private int LargeCommonFish = 0;

    private int SmallRareFish = 0;
    private int MediumRareFish = 0;
    private int LargeRareFish = 0;

    private int SmallEpicFish = 0;
    private int MediumEpicFish = 0;
    private int LargeEpicFish = 0;

    private int SmallMythicalFIsh = 0;
    private int MediumMythicalFIsh = 0;
    private int LargeMythicalFIsh = 0;

    private int SmallLegendaryFish = 0;
    private int MediumLegendaryFish = 0;
    private int LargeLegendaryFish = 0;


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
        FishTextUpdate();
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

    public void FishTextUpdate()
    {
        CommonFishText.text = "CommonFish = " + "Small: " + SmallCommonFish + " Medium: " + MediumCommonFish + " Large: " + LargeCommonFish.ToString();
        RareFishText.text = "RareFish = " + "Small: " + SmallRareFish + " Medium: " + MediumRareFish + " Large: " + LargeRareFish.ToString();
        EpicFishText.text = "EpicFish = " + "Small: " + SmallEpicFish + " Medium: " + MediumEpicFish + " Large: " + LargeEpicFish.ToString();
        MythicalFIshText.text = "MythicalFIsh = " + "Small: " + SmallMythicalFIsh + " Medium: " + MediumMythicalFIsh + " Large: " + LargeMythicalFIsh.ToString();
        LegendaryFishText.text = "LegendaryFish = " + "Small: " + SmallLegendaryFish + " Medium: " + MediumLegendaryFish + " Large: " + LargeLegendaryFish.ToString();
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
                            SmallCommonFish += 1;
                        Debug.Log("Small CommonFish");
                    }
                    else if(aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumCommonFish += 1;
                        Debug.Log("Medium CommonFish");
                    }
                    else if(aa > 0.666666f && aa < 1f)
                    {
                            LargeCommonFish += 1;
                        Debug.Log("Large CommonFish");
                    }
                }
                if (rr > 0.375f && rr < 0.6666666666666667f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallRareFish += 1;
                        Debug.Log("Small RareFish;");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumRareFish += 1;
                        Debug.Log("Medium RareFish;");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeRareFish += 1;
                        Debug.Log("Large RareFish;");
                    }
                }
                else if (rr > 0.6666666666666667f && rr < 0.875f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallEpicFish += 1;
                        Debug.Log("Small EpicFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumEpicFish += 1;
                        Debug.Log("Medium EpicFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeEpicFish += 1;
                        Debug.Log("Large EpicFish");
                    }
                }
                else if(rr > 0.875f && rr < 1f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallMythicalFIsh += 1;
                        Debug.Log("Small MythicalFIsh");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumMythicalFIsh += 1;
                        Debug.Log("Medium MythicalFIsh");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeMythicalFIsh += 1;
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
                            SmallCommonFish += 1;
                        Debug.Log("Small CommonFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumCommonFish += 1;
                        Debug.Log("Medium CommonFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeCommonFish += 1;
                        Debug.Log("Large CommonFish");
                    }
                }
                else if(rr > 0.375f && rr < 0.6666666666666667f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallRareFish += 1;
                        Debug.Log("Small RareFish;");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumRareFish += 1;
                        Debug.Log("Medium RareFish;");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeRareFish += 1;
                        Debug.Log("Large RareFish;");
                    }
                }
                else if(rr > 0.6666666666666667f && rr < 0.875f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallEpicFish += 1;
                        Debug.Log("Small EpicFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumEpicFish += 1;
                        Debug.Log("Medium EpicFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeEpicFish += 1;
                        Debug.Log("Large EpicFish");
                    }
                }
                else if(rr > 0.875f && rr < 1f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallMythicalFIsh += 1;
                        Debug.Log("Small MythicalFIsh");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumMythicalFIsh += 1;
                        Debug.Log("Medium MythicalFIsh");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeMythicalFIsh += 1;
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
                            SmallCommonFish += 1;
                        Debug.Log("Small CommonFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumCommonFish += 1;
                        Debug.Log("Medium CommonFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeCommonFish += 1;
                        Debug.Log("Large CommonFish");
                    }
                }
                else if(rr > 0.375f && rr < 0.6666666666666667f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallRareFish += 1;
                        Debug.Log("Small RareFish;");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {  
                            MediumRareFish += 1;
                        Debug.Log("Medium RareFish;");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeRareFish += 1;
                        Debug.Log("Large RareFish;");
                    }
                }
                else if(rr > 0.6666666666666667f && rr < 0.875f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallEpicFish += 1;
                        Debug.Log("Small EpicFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumEpicFish += 1;
                        Debug.Log("Medium EpicFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeEpicFish += 1;
                        Debug.Log("Large EpicFish");
                    }
                }
                else if(rr > 0.875f && rr < 1f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallMythicalFIsh += 1;
                        Debug.Log("Small MythicalFIsh");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumMythicalFIsh += 1;
                        Debug.Log("Medium MythicalFIsh");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeMythicalFIsh += 1;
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
                            SmallCommonFish += 1;
                        Debug.Log("Small CommonFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumCommonFish += 1;
                        Debug.Log("Medium CommonFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeCommonFish += 1;
                        Debug.Log("Large CommonFish");
                    }
                }
                else if(rr > 0.4090909090909091f && rr < 0.7272727272727273f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallRareFish += 1;
                        Debug.Log("Small RareFish;");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumRareFish += 1;
                        Debug.Log("Medium RareFish;");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeRareFish += 1;
                        Debug.Log("Large RareFish;");
                    }
                }
                else if(rr > 0.7272727272727273f && rr < 0.9545454545454546f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallEpicFish += 1;
                        Debug.Log("Small EpicFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumEpicFish += 1;
                        Debug.Log("Medium EpicFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeEpicFish += 1;
                        Debug.Log("Large EpicFish");
                    }
                }
                else if(rr > 0.9545454545454546f && rr < 1f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallLegendaryFish += 1;
                        Debug.Log("Small LegendaryFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumLegendaryFish += 1;
                        Debug.Log("Medium LegendaryFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeLegendaryFish += 1;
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
                            SmallCommonFish += 1;
                        Debug.Log("Small CommonFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumCommonFish += 1;
                        Debug.Log("Medium CommonFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeCommonFish += 1;
                        Debug.Log("Large CommonFish");
                    }
                }
                else if(rr > 0.5294117647058824f && rr < 0.9411764705882353f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallRareFish += 1;
                        Debug.Log("Small RareFish;");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumRareFish += 1;
                        Debug.Log("Medium RareFish;");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeRareFish += 1;
                        Debug.Log("Large RareFish;");
                    }
                }
                else if(rr > 0.9411764705882353f && rr < 1f)
                {
                    check = 1;
                    if (aa > 0f && aa < 0.333333f)
                    {
                            SmallLegendaryFish += 1;
                        Debug.Log("Small LegendaryFish");
                    }
                    else if (aa > 0.333333f && aa < 0.666666f)
                    {
                            MediumLegendaryFish += 1;
                        Debug.Log("Medium LegendaryFish");
                    }
                    else if (aa > 0.666666f && aa < 1f)
                    {
                            LargeLegendaryFish += 1;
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
