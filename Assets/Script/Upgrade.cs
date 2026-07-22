using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class Upgrade : MonoBehaviour
{

    public int UpgradeBoat = 0;
    public TextMeshProUGUI LevelText;
    public TextMeshProUGUI CoinText;
    public FishSale FishSale;

    public GameObject Boat1;
    public GameObject Boat2;
    public GameObject Boat3;

    void Start()
    {

    }


    void Update()
    {
        CheckUpdate();
        
    }


    void CheckUpdate()
    {
        if (UpgradeBoat == 0)
        {
            LevelText.SetText("Boat Level 1 > Level 2 ");
            CoinText.SetText("10000");
        }
        if (UpgradeBoat == 1)
        {
            LevelText.SetText("Boat Level 2 > Level 3 ");
            CoinText.SetText("20000");
        }
        if (UpgradeBoat == 2)
        {
            LevelText.SetText("Boat Level 3 > Level 4 ");
            CoinText.SetText("30000");
        }
        if (UpgradeBoat == 3)
        {
            LevelText.SetText("Boat Level 4 ");
            CoinText.SetText("MAX");
        }
    }

    public void ClickUpdateBoat()
    {
        Boat1.SetActive(UpgradeBoat == 0);
        Boat2.SetActive(UpgradeBoat == 1);
        Boat3.SetActive(UpgradeBoat >= 2);

        if (UpgradeBoat == 0)
        {
            if (FishSale.AddCoin >= 10000)
            {
            FishSale.AddCoin -= 10000;
            UpgradeBoat += 1;

            }
        }
        else if (UpgradeBoat == 1)
        {
            if (FishSale.AddCoin >= 20000)
            {
            FishSale.AddCoin -= 20000;
            UpgradeBoat += 1;

            }
        }
        else if (UpgradeBoat == 2)
        {
            if (FishSale.AddCoin >= 30000)
            {
            FishSale.AddCoin -= 30000;
            UpgradeBoat += 1;

            }
        }

        
    }
}
