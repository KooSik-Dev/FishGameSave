using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UIElements;

public class FishSale : MonoBehaviour
{
    public FishProbability RoadFishData;

    public int SmallAdditionalPrice = 1000;
    public int MediumAdditionalPrice = 3000;
    public int LargeAdditionalPrice = 9000;

    public int Common = 1000;
    public int Rare = 2000;
    public int Epic = 4000;
    public int Mythical = 8000;
    public int Legendary = 12000;

    public int AddCoin = 0;

    private int SmallCommonFish;
    private int MediumCommonFish;
    private int LargeCommonFish;

    private int SmallRareFish;
    private int MediumRareFish;
    private int LargeRareFish;

    private int SmallEpicFish;
    private int MediumEpicFish;
    private int LargeEpicFish;

    private int SmallMythicalFIsh;
    private int MediumMythicalFIsh;
    private int LargeMythicalFIsh;

    private int SmallLegendaryFish;
    private int MediumLegendaryFish;
    private int LargeLegendaryFish;


    public GameObject SmallCommonFishs;
    public GameObject MediumCommonFishs;
    public GameObject LargeCommonFishs;

    public GameObject SmallRareFishs;
    public GameObject MediumRareFishs;
    public GameObject LargeRareFishs;

    public GameObject SmallEpicFishs;
    public GameObject MediumEpicFishs;
    public GameObject LargeEpicFishs;

    public GameObject SmallMythicalFIshs;
    public GameObject MediumMythicalFIshs;
    public GameObject LargeMythicalFIshs;

    public GameObject SmallLegendaryFishs;
    public GameObject MediumLegendaryFishs;
    public GameObject LargeLegendaryFishs;


    void Start()
    {
        SmallCommonFish = Common + SmallAdditionalPrice;
        MediumCommonFish = Common + MediumAdditionalPrice;
        LargeCommonFish = Common + LargeAdditionalPrice;

        SmallRareFish = Rare + SmallAdditionalPrice;
        MediumRareFish = Rare + MediumAdditionalPrice;
        LargeRareFish = Rare + LargeAdditionalPrice;

        SmallEpicFish = Epic + SmallAdditionalPrice;
        MediumEpicFish = Epic + MediumAdditionalPrice;
        LargeEpicFish = Epic + LargeAdditionalPrice;

        SmallMythicalFIsh = Mythical + SmallAdditionalPrice;
        MediumMythicalFIsh = Mythical + MediumAdditionalPrice;
        LargeMythicalFIsh = Mythical + LargeAdditionalPrice;

        SmallLegendaryFish = Legendary + SmallAdditionalPrice;
        MediumLegendaryFish = Legendary + MediumAdditionalPrice;
        LargeLegendaryFish = Legendary + LargeAdditionalPrice;
    }

    void Update()
    {
        SaleFishUpdate();
    }

    public void SaleFishUpdate()
    {
        if (RoadFishData != null)
        {

            if (RoadFishData.SmallCommonFish > 0)
            {
                SmallCommonFishs.SetActive(true);
            }
            else
            {
                SmallCommonFishs.SetActive(false);
            }
            if (RoadFishData.MediumCommonFish > 0)
            {
                MediumCommonFishs.SetActive(true);
            }
            else
            {
                MediumCommonFishs.SetActive(false);
            }
            if (RoadFishData.LargeCommonFish > 0)
            {
                LargeCommonFishs.SetActive(true);
            }
            else
            {
                LargeCommonFishs.SetActive(false);
            }

            if (RoadFishData.SmallRareFish > 0)
            {
                SmallRareFishs.SetActive(true);
            }
            else
            {
                SmallRareFishs.SetActive(false);
            }
            if (RoadFishData.MediumRareFish > 0)
            {
                MediumRareFishs.SetActive(true);
            }
            else
            {
                MediumRareFishs.SetActive(false);
            }
            if (RoadFishData.LargeRareFish > 0)
            {
                LargeRareFishs.SetActive(true);
            }
            else
            {
                LargeRareFishs.SetActive(false);
            }

            if (RoadFishData.SmallEpicFish > 0)
            {
                SmallEpicFishs.SetActive(true);
            }
            else
            {
                SmallEpicFishs.SetActive(false);
            }
            if (RoadFishData.MediumEpicFish > 0)
            {
                MediumEpicFishs.SetActive(true);
            }
            else
            {
                MediumEpicFishs.SetActive(false);
            }
            if (RoadFishData.LargeEpicFish > 0)
            {
                LargeEpicFishs.SetActive(true);
            }
            else
            {
                LargeEpicFishs.SetActive(false);
            }

            if (RoadFishData.SmallMythicalFIsh > 0)
            {
                SmallMythicalFIshs.SetActive(true);
            }
            else
            {
                SmallMythicalFIshs.SetActive(false);
            }
            if (RoadFishData.MediumMythicalFIsh > 0)
            {
                MediumMythicalFIshs.SetActive(true);
            }
            else
            {
                MediumMythicalFIshs.SetActive(false);
            }
            if (RoadFishData.LargeMythicalFIsh > 0)
            {
                LargeMythicalFIshs.SetActive(true);
            }
            else
            {
                LargeMythicalFIshs.SetActive(false);
            }

            if (RoadFishData.SmallLegendaryFish > 0)
            {
                SmallLegendaryFishs.SetActive(true);
            }
            else
            {
                SmallLegendaryFishs.SetActive(false);
            }
            if (RoadFishData.MediumLegendaryFish > 0)
            {
                MediumLegendaryFishs.SetActive(true);
            }
            else
            {
                MediumLegendaryFishs.SetActive(false);
            }
            if (RoadFishData.LargeLegendaryFish > 0)
            {
                LargeLegendaryFishs.SetActive(true);
            }
            else
            {
                LargeLegendaryFishs.SetActive(false);
            }
        }
    }

    public void aSmallCommonFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += SmallCommonFish;
            RoadFishData.SmallCommonFish -= 1;
            Debug.Log("일반 소형 물고기 1마리 감소됨!");
        }
    }
    public void aMediumCommonFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += MediumCommonFish;
            RoadFishData.MediumCommonFish -= 1;
            Debug.Log("일반 중형 물고기 1마리 감소됨!");
        }
    }
    public void aLargeCommonFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += LargeCommonFish;
            RoadFishData.LargeCommonFish -= 1;
            Debug.Log("일반 대형 물고기 1마리 감소됨!");
        }
    }



    public void aSmallRareFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += SmallRareFish;
            RoadFishData.SmallRareFish -= 1;
            Debug.Log("희귀 소형 물고기 1마리 감소됨!");
        }
    }
    public void aMediumRareFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += MediumRareFish;
            RoadFishData.MediumRareFish -= 1;
            Debug.Log("희귀 중형 물고기 1마리 감소됨!");
        }
    }
    public void aLargeRareFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += LargeRareFish;
            RoadFishData.LargeRareFish -= 1;
            Debug.Log("희귀 대형 물고기 1마리 감소됨!");
        }
    }



    public void aSmallEpicFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += SmallEpicFish;
            RoadFishData.SmallEpicFish -= 1;
            Debug.Log("에픽 소형 물고기 1마리 감소됨!");
        }
    }
    public void aMediumEpicFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += MediumEpicFish;
            RoadFishData.MediumEpicFish -= 1;
            Debug.Log("에픽 중형 물고기 1마리 감소됨!");
        }
    }
    public void aLargeEpicFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += LargeEpicFish;
            RoadFishData.LargeEpicFish -= 1;
            Debug.Log("에픽 대형 물고기 1마리 감소됨!");
        }
    }



    public void aSmallMythicalFIsh()
    {
        if (RoadFishData != null)
        {
            AddCoin += SmallMythicalFIsh;
            RoadFishData.SmallMythicalFIsh -= 1;
            Debug.Log("신화 소형 물고기 1마리 감소됨!");
        }
    }
    public void aMediumMythicalFIsh()
    {
        if (RoadFishData != null)
        {
            AddCoin += MediumMythicalFIsh;
            RoadFishData.MediumMythicalFIsh -= 1;
            Debug.Log("신화 중형 물고기 1마리 감소됨!");
        }
    }
    public void aLargeMythicalFIsh()
    {
        if (RoadFishData != null)
        {
            AddCoin += LargeMythicalFIsh;
            RoadFishData.LargeMythicalFIsh -= 1;
            Debug.Log("신화 대형 물고기 1마리 감소됨!");
        }
    }



    public void aSmallLegendaryFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += SmallLegendaryFish;
            RoadFishData.SmallLegendaryFish -= 1;
            Debug.Log("레전더리 소형 물고기 1마리 감소됨!");
        }
    }
    public void aMediumLegendaryFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += MediumLegendaryFish;
            RoadFishData.MediumLegendaryFish -= 1;
            Debug.Log("레전더리 중형 물고기 1마리 감소됨!");
        }
    }
    public void aLargeLegendaryFish()
    {
        if (RoadFishData != null)
        {
            AddCoin += LargeLegendaryFish;
            RoadFishData.LargeLegendaryFish -= 1;
            Debug.Log("레전더리 대형 물고기 1마리 감소됨!");
        }
    }

}
