using TMPro;
using UnityEngine;

public class FishProbability : MonoBehaviour
{
    public TextMeshProUGUI CommonFishText;
    public TextMeshProUGUI RareFishText;
    public TextMeshProUGUI EpicFishText;
    public TextMeshProUGUI MythicalFIshText;
    public TextMeshProUGUI LegendaryFishText;

    public int SmallCommonFish = 0;
    public int MediumCommonFish = 0;
    public int LargeCommonFish = 0;

    public int SmallRareFish = 0;
    public int MediumRareFish = 0;
    public int LargeRareFish = 0;

    public int SmallEpicFish = 0;
    public int MediumEpicFish = 0;
    public int LargeEpicFish = 0;

    public int SmallMythicalFIsh = 0;
    public int MediumMythicalFIsh = 0;
    public int LargeMythicalFIsh = 0;

    public int SmallLegendaryFish = 0;
    public int MediumLegendaryFish = 0;
    public int LargeLegendaryFish = 0;




    public int FriedFish = 0;
    public int SpicyBraisedFish = 0;
    public int RowFish = 0;





    public GameObject FishReceived;
    public SunAndTime ScriptSlot;

    public int check = 0;

    public float Clear = 0;
    public float Cloudy = 0;
    public float Rain = 0;
    public float Wind = 0;
    public float Storm = 0;

    public float successRate = 0.05f;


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
                    else if (rr > 0.875f && rr < 1f)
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
                    else if (rr > 0.375f && rr < 0.6666666666666667f)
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
                    else if (rr > 0.875f && rr < 1f)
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
                    else if (rr > 0.375f && rr < 0.6666666666666667f)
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
                    else if (rr > 0.875f && rr < 1f)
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
                    else if (rr > 0.4090909090909091f && rr < 0.7272727272727273f)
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
                    else if (rr > 0.7272727272727273f && rr < 0.9545454545454546f)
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
                    else if (rr > 0.9545454545454546f && rr < 1f)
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
                    else if (rr > 0.5294117647058824f && rr < 0.9411764705882353f)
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
                    else if (rr > 0.9411764705882353f && rr < 1f)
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