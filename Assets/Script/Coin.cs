using TMPro;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public TextMeshProUGUI CoinText;
    public FishSale FishSale;
    void Start()
    {
        
    }

    
    void Update()
    {
        CoinUpdate();
    }

    void CoinUpdate()
    {
        CoinText.text = FishSale.AddCoin.ToString();
    }
}
