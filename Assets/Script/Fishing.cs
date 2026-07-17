using UnityEngine;

public class Fishing : MonoBehaviour
{
    public GameObject FishingButton;
    public GameObject FishClickCanvas;
    public GameObject FishReceived;

    public GameObject FishButton1;
    public GameObject FishButton2;
    public GameObject FishButton3;
    public GameObject FishButton4;
    public GameObject FishButton5;

    private int Fishingif = 0;
    private int FishClick = 0;

    void Start()
    {
        
    }


    void Update()
    {
        buttonPressDetected();
    }

    public void FishingButtonClick()
    {
        if (Fishingif == 0)
        {
            Fishingif = 1;
            Debug.Log("1");
        }
        else
        {
            Fishingif = 0;
            Debug.Log("0");
        }
    }

    public void buttonPressDetected()
    {
        if (Fishingif == 1)
        {
            FishingButton.SetActive(false);
            FishClickCanvas.SetActive(true);
        }

        if (FishClick == 5)
        {
            Fishingif = 0;
            FishReceived.SetActive(true);
            FishClickCanvas.SetActive(false);

            FishButton1.SetActive(true);
            FishButton2.SetActive(true);
            FishButton3.SetActive(true);
            FishButton4.SetActive(true);
            FishButton5.SetActive(true);

            FishClick = 0;
        }
    }

    public void FIshButton1()
    {
        FishClick += 1;
        FishButton1.SetActive(false);
        Debug.Log(FishClick);
    }

    public void FIshButton2()
    {
        FishClick += 1;
        FishButton2.SetActive(false);
        Debug.Log(FishClick);
    }

    public void FIshButton3()
    {
        FishClick += 1;
        FishButton3.SetActive(false);
        Debug.Log(FishClick);
    }

    public void FIshButton4()
    {
        FishClick += 1;
        FishButton4.SetActive(false);
        Debug.Log(FishClick);
    }

    public void FIshButton5()
    {
        FishClick += 1;
        FishButton5.SetActive(false);
        Debug.Log(FishClick);
    }
}
