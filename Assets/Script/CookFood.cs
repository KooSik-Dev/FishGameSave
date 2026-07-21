using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CookFood : MonoBehaviour
{
    public FishSale fishSale;
    public FishProbability FishProbability;
    public GameObject FishButtonColor;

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


    public int FishBowl = 0;
    public TextMeshProUGUI FishText;
    public TextMeshProUGUI DishCostCoin;

    void Start()
    {
        
    }

    void Update()
    {
        FishSetActive();
        Fishnumber();
        CoinCount();
    }

    public void DishFoodFried()
    {
        if (fishSale != null)
        {
            if (FishBowl == 1)
            {
                if (fishSale.AddCoin >= 20000)
                {
                    fishSale.AddCoin -= 20000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 2)
            {
                if (fishSale.AddCoin >= 18000)
                {
                    fishSale.AddCoin -= 18000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 3)
            {
                if (fishSale.AddCoin >= 16000)
                {
                    fishSale.AddCoin -= 16000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 4)
            {
                if (fishSale.AddCoin >= 15000)
                {
                    fishSale.AddCoin -= 15000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 5)
            {
                if (fishSale.AddCoin >= 14000)
                {
                    fishSale.AddCoin -= 14000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 6)
            {
                if (fishSale.AddCoin >= 13000)
                {
                    fishSale.AddCoin -= 13000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 7)
            {
                if (fishSale.AddCoin >= 10000)
                {
                    fishSale.AddCoin -= 10000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 8)
            {
                if (fishSale.AddCoin >= 8000)
                {
                    fishSale.AddCoin -= 8000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 9)
            {
                if (fishSale.AddCoin >= 4000)
                {
                    fishSale.AddCoin -= 4000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 10)
            {
                if (fishSale.AddCoin >= 2000)
                {
                    fishSale.AddCoin -= 2000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 11)
            {
                if (fishSale.AddCoin >= 1000)
                {
                    fishSale.AddCoin -= 1000;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 12)
            {
                if (fishSale.AddCoin >= 800)
                {
                    fishSale.AddCoin -= 800;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 13)
            {
                if (fishSale.AddCoin >= 400)
                {
                    fishSale.AddCoin -= 400;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 14)
            {
                if (fishSale.AddCoin >= 200)
                {
                    fishSale.AddCoin -= 200;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 15)
            {
                if (fishSale.AddCoin >= 100)
                {
                    fishSale.AddCoin -= 100;
                    FishProbability.FriedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
        }
    }
    public void DishFoodSpicyBraised()
    {
        if (fishSale != null)
        {
            if (FishBowl == 1)
            {
                if (fishSale.AddCoin >= 20000)
                {
                    fishSale.AddCoin -= 20000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 2)
            {
                if (fishSale.AddCoin >= 18000)
                {
                    fishSale.AddCoin -= 18000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 3)
            {
                if (fishSale.AddCoin >= 16000)
                {
                    fishSale.AddCoin -= 16000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 4)
            {
                if (fishSale.AddCoin >= 15000)
                {
                    fishSale.AddCoin -= 15000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 5)
            {
                if (fishSale.AddCoin >= 14000)
                {
                    fishSale.AddCoin -= 14000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 6)
            {
                if (fishSale.AddCoin >= 13000)
                {
                    fishSale.AddCoin -= 13000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 7)
            {
                if (fishSale.AddCoin >= 10000)
                {
                    fishSale.AddCoin -= 10000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 8)
            {
                if (fishSale.AddCoin >= 8000)
                {
                    fishSale.AddCoin -= 8000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 9)
            {
                if (fishSale.AddCoin >= 4000)
                {
                    fishSale.AddCoin -= 4000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 10)
            {
                if (fishSale.AddCoin >= 2000)
                {
                    fishSale.AddCoin -= 2000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 11)
            {
                if (fishSale.AddCoin >= 1000)
                {
                    fishSale.AddCoin -= 1000;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 12)
            {
                if (fishSale.AddCoin >= 800)
                {
                    fishSale.AddCoin -= 800;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 13)
            {
                if (fishSale.AddCoin >= 400)
                {
                    fishSale.AddCoin -= 400;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 14)
            {
                if (fishSale.AddCoin >= 200)
                {
                    fishSale.AddCoin -= 200;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 15)
            {
                if (fishSale.AddCoin >= 100)
                {
                    fishSale.AddCoin -= 100;
                    FishProbability.SpicyBraisedFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
        }
    }
    public void DishFoodRow()
    {
        if (fishSale != null)
        {
            if (FishBowl == 1)
            {
                if (fishSale.AddCoin >= 20000)
                {
                    fishSale.AddCoin -= 20000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 2)
            {
                if (fishSale.AddCoin >= 18000)
                {
                    fishSale.AddCoin -= 18000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 3)
            {
                if (fishSale.AddCoin >= 16000)
                {
                    fishSale.AddCoin -= 16000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 4)
            {
                if (fishSale.AddCoin >= 15000)
                {
                    fishSale.AddCoin -= 15000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 5)
            {
                if (fishSale.AddCoin >= 14000)
                {
                    fishSale.AddCoin -= 14000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 6)
            {
                if (fishSale.AddCoin >= 13000)
                {
                    fishSale.AddCoin -= 13000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 7)
            {
                if (fishSale.AddCoin >= 10000)
                {
                    fishSale.AddCoin -= 10000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 8)
            {
                if (fishSale.AddCoin >= 8000)
                {
                    fishSale.AddCoin -= 8000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 9)
            {
                if (fishSale.AddCoin >= 4000)
                {
                    fishSale.AddCoin -= 4000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 10)
            {
                if (fishSale.AddCoin >= 2000)
                {
                    fishSale.AddCoin -= 2000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 11)
            {
                if (fishSale.AddCoin >= 1000)
                {
                    fishSale.AddCoin -= 1000;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 12)
            {
                if (fishSale.AddCoin >= 800)
                {
                    fishSale.AddCoin -= 800;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 13)
            {
                if (fishSale.AddCoin >= 400)
                {
                    fishSale.AddCoin -= 400;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 14)
            {
                if (fishSale.AddCoin >= 200)
                {
                    fishSale.AddCoin -= 200;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
            if (FishBowl == 15)
            {
                if (fishSale.AddCoin >= 100)
                {
                    fishSale.AddCoin -= 100;
                    FishProbability.RowFish++;
                    FishBowl = 0;
                    FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
                    FishText.text = ("Not Fish");
                }
            }
        }
    }

    void CoinCount()
    {
        if (FishBowl == 0) { DishCostCoin.text = "0"; }
        if (FishBowl == 1) { DishCostCoin.text = "20000"; }
        if (FishBowl == 2) { DishCostCoin.text = "18000"; }
        if (FishBowl == 3) { DishCostCoin.text = "16000"; }
        if (FishBowl == 4) { DishCostCoin.text = "15000"; }
        if (FishBowl == 5) { DishCostCoin.text = "14000"; }
        if (FishBowl == 6) { DishCostCoin.text = "13000"; }
        if (FishBowl == 7) { DishCostCoin.text = "10000"; }
        if (FishBowl == 8) { DishCostCoin.text = "8000"; }
        if (FishBowl == 9) { DishCostCoin.text = "4000"; }
        if (FishBowl == 10) { DishCostCoin.text = "2000"; }
        if (FishBowl == 11) { DishCostCoin.text = "1000"; }
        if (FishBowl == 12) { DishCostCoin.text = "800"; }
        if (FishBowl == 13) { DishCostCoin.text = "400"; }
        if (FishBowl == 14) { DishCostCoin.text = "200"; }
        if (FishBowl == 15) { DishCostCoin.text = "100"; }
    }

    void Fishnumber()
    {
        if (FishProbability != null)
        {
            int Number1 = FishProbability.SmallCommonFish;
            int Number2 = FishProbability.MediumCommonFish;
            int Number3 = FishProbability.LargeCommonFish;
            int Number4 = FishProbability.SmallRareFish;
            int Number5 = FishProbability.MediumRareFish;
            int Number6 = FishProbability.LargeRareFish;
            int Number7 = FishProbability.SmallEpicFish;
            int Number8 = FishProbability.MediumEpicFish;
            int Number9 = FishProbability.LargeEpicFish;
            int Number10 = FishProbability.SmallMythicalFIsh;
            int Number11 = FishProbability.MediumMythicalFIsh;
            int Number12 = FishProbability.LargeMythicalFIsh;
            int Number13 = FishProbability.SmallLegendaryFish;
            int Number14 = FishProbability.MediumLegendaryFish;
            int Number15 = FishProbability.LargeLegendaryFish;
        }
    }
    void FishSetActive()
    {
        SmallCommonFishs.SetActive(FishProbability.SmallCommonFish > 0);
        MediumCommonFishs.SetActive(FishProbability.MediumCommonFish > 0);
        LargeCommonFishs.SetActive(FishProbability.LargeCommonFish > 0);

        SmallRareFishs.SetActive(FishProbability.SmallRareFish > 0);
        MediumRareFishs.SetActive(FishProbability.MediumRareFish > 0);
        LargeRareFishs.SetActive(FishProbability.LargeRareFish > 0);

        SmallEpicFishs.SetActive(FishProbability.SmallEpicFish > 0);
        MediumEpicFishs.SetActive(FishProbability.MediumEpicFish > 0);
        LargeEpicFishs.SetActive(FishProbability.LargeEpicFish > 0);

        SmallMythicalFIshs.SetActive(FishProbability.SmallMythicalFIsh > 0);
        MediumMythicalFIshs.SetActive(FishProbability.MediumMythicalFIsh > 0);
        LargeMythicalFIshs.SetActive(FishProbability.LargeMythicalFIsh > 0);

        SmallLegendaryFishs.SetActive(FishProbability.SmallLegendaryFish > 0);
        MediumLegendaryFishs.SetActive(FishProbability.MediumLegendaryFish > 0);
        LargeLegendaryFishs.SetActive(FishProbability.LargeLegendaryFish > 0);
    }

    public void DishFood(int number)
    {
        
        if (FishBowl <= 0)
        {
            Debug.Log("누른버튼" + number);
            FishBowl = number;

            if (FishProbability != null)
            {
                if (number == 1) { FishProbability.SmallCommonFish--; FishText.text = "Small Common Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(148, 224, 50, 255); }
                if (number == 2) { FishProbability.MediumCommonFish--; FishText.text = "Medium Common Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(148, 224, 50, 255); }
                if (number == 3) { FishProbability.LargeCommonFish--; FishText.text = "Large Common Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(148, 224, 50, 255); }
                if (number == 4) { FishProbability.SmallRareFish--; FishText.text = "Small Rare Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(0, 213, 255, 255); }
                if (number == 5) { FishProbability.MediumRareFish--; FishText.text = "Medium Rare Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(0, 213, 255, 255); }
                if (number == 6) { FishProbability.LargeRareFish--; FishText.text = "Large Rare Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(0, 213, 255, 255); }
                if (number == 7) { FishProbability.SmallEpicFish--; FishText.text = "Small Epic Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(207, 59, 255, 255); }
                if (number == 8) { FishProbability.MediumEpicFish--; FishText.text = "Medium Epic Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(207, 59, 255, 255); }
                if (number == 9) { FishProbability.LargeEpicFish--; FishText.text = "Large Epic Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(207, 59, 255, 255); }
                if (number == 10) { FishProbability.SmallMythicalFIsh--; FishText.text = "Small Mythical FIsh"; FishButtonColor.GetComponent<Image>().color = new Color32(255, 51, 51, 255); }
                if (number == 11) { FishProbability.MediumMythicalFIsh--; FishText.text = "Medium Mythical FIsh"; FishButtonColor.GetComponent<Image>().color = new Color32(255, 51, 51, 255); }
                if (number == 12) { FishProbability.LargeMythicalFIsh--; FishText.text = "Large Mythical FIsh"; FishButtonColor.GetComponent<Image>().color = new Color32(255, 51, 51, 255); }
                if (number == 13) { FishProbability.SmallLegendaryFish--; FishText.text = "Small Legendary Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(255, 235, 4, 255); }
                if (number == 14) { FishProbability.MediumLegendaryFish--; FishText.text = "Medium Legendary Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(255, 235, 4, 255); }
                if (number == 15) { FishProbability.LargeLegendaryFish--; FishText.text = "Large Legendary Fish"; FishButtonColor.GetComponent<Image>().color = new Color32(255, 235, 4, 255); }
            }

            FishBowl = number;
        }
    }

    public void Fishbutton()
    {
        if (FishBowl > 0)
        {
            if (FishBowl == 1) FishProbability.SmallCommonFish++;
            if (FishBowl == 2) FishProbability.MediumCommonFish++;
            if (FishBowl == 3) FishProbability.LargeCommonFish++;
            if (FishBowl == 4) FishProbability.SmallRareFish++;
            if (FishBowl == 5) FishProbability.MediumRareFish++;
            if (FishBowl == 6) FishProbability.LargeRareFish++;
            if (FishBowl == 7) FishProbability.SmallEpicFish++;
            if (FishBowl == 8) FishProbability.MediumEpicFish++;
            if (FishBowl == 9) FishProbability.LargeEpicFish++;
            if (FishBowl == 10) FishProbability.SmallMythicalFIsh++;
            if (FishBowl == 11) FishProbability.MediumMythicalFIsh++;
            if (FishBowl == 12) FishProbability.LargeMythicalFIsh++;
            if (FishBowl == 13) FishProbability.SmallLegendaryFish++;
            if (FishBowl == 14) FishProbability.MediumLegendaryFish++;
            if (FishBowl == 15) FishProbability.LargeLegendaryFish++;
        }
        FishButtonColor.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
        FishText.text = ("Not Fish");
        FishBowl = 0;
    }
}
