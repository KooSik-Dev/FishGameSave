using TMPro;
using UnityEngine;

public class SunAndTime : MonoBehaviour
{
    private float SunMoveSpeed = 0.6f;
    private float SecondSpeed = 144f;

    public int Hour = 0;
    public int Minute = 0;
    public float Second = 0f;

    private string HourZero = "";
    private string MinuteZero = "";

    public TextMeshProUGUI TimeText;
    private bool SpeedTimeKeys = false;

    void Start()
    {
        
    }


    void Update()
    {
        Second += Time.deltaTime * SecondSpeed;
        SunMove();
        SpeedTimeKey();
        TimeText.text = HourZero + Hour + ":" + MinuteZero + Minute;

        if (Second >= 60.0f)
        {
            Minute += 1;
            Second = 0f;
        }

        if (Minute >= 60)
        {
            Hour += 1;
            Minute = 0;
        }

        if (Hour == 24)
        {
            Second = 0f;
            Minute = 0;
            Hour = 0;
        }

        if (Hour <= 9)
        {
            HourZero = "0";
        }
        else
        {
            HourZero = "";
        }

        if (Minute <= 9)
        {
            MinuteZero = "0";
        }
        else
        {
            MinuteZero = "";
        }

    }

    void SunMove()
    {
        transform.Rotate(SunMoveSpeed * Time.deltaTime, 0, 0);
    }

    void SpeedTimeKey()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            if (SpeedTimeKeys == false)
            {
                SpeedTimeKeys = true;
                SecondSpeed = 1440f;
                SunMoveSpeed = 6f;
            }
            else
            {
                SpeedTimeKeys = false;
                SecondSpeed = 144f;
                SunMoveSpeed = 0.6f;
            }
        }

    }
}
