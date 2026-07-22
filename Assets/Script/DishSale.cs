using UnityEngine;

public class DishSale : MonoBehaviour
{

    public FishProbability FishProbability;

    public FishSale FishSale;

    public GameObject FriedFish;
    public GameObject SpicyBraisedFish;
    public GameObject RowFish;

    void Start()
    {
        
    }

    
    void Update()
    {
        MyDishUI();
    }

    void MyDishUI()
    {
     
        FriedFish.SetActive(FishProbability.FriedFish > 0);
        SpicyBraisedFish.SetActive(FishProbability.SpicyBraisedFish > 0);
        RowFish.SetActive(FishProbability.RowFish > 0);
    
    }

    public void FoodButton(int number)
    {
        if (number == 1) { FishProbability.FriedFish--; FishSale.AddCoin += 30000; }
        if (number == 2) { FishProbability.SpicyBraisedFish--; FishSale.AddCoin += 30000; }
        if (number == 3) { FishProbability.FriedFish--; FishSale.AddCoin += 30000; }
    }
}
