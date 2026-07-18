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

    private int WeatherTIme = 0;
    private int WeatherChangeCheck = 1;

    public TextMeshProUGUI WeatherText;

    public float Clear = 0;
    public float Cloudy = 0;
    public float Rain = 0;
    public float Wind = 0;
    public float Storm = 0;

    void Start()
    {
        
    }


    void Update()
    {
        Times();
        SunMove();
        SpeedTimeKey();
        WeatherChange();
    }

    void WeatherChange()
    {
        if (WeatherTIme == 3)
        {
            WeatherTIme = 0;
            WeatherChangeCheck = 1;
        }

        if (WeatherChangeCheck == 1)
        {
            Clear = 0;
            Cloudy = 0;
            Rain = 0;
            Wind = 0;
            Storm = 0;


            float WeatherRandom = Random.value;

                WeatherChangeCheck = 0;
                
            if (WeatherRandom > 0f && WeatherRandom < 0.2f)
            {
                Clear = 1;
                WeatherText.text = "Clear";
            }
            else if (WeatherRandom > 0.2f && WeatherRandom < 0.4f)
            {
                Cloudy = 1;
                WeatherText.text = "Cloudy";
            }
            else if (WeatherRandom > 0.4f && WeatherRandom < 0.6f)
            {
                Rain = 1;
                WeatherText.text = "Rain";
            }
            else if (WeatherRandom > 0.6f && WeatherRandom < 0.8f)
            {
                Wind = 1;
                WeatherText.text = "Wind";
            }
            else if (WeatherRandom > 0.8f && WeatherRandom < 1f)
            {
                Storm = 1;
                WeatherText.text = "Storm";
            }

            Debug.Log("¸¼À½" + Clear + ", Èå¸²" + Cloudy + ", ºñ" + Rain + ", ¹Ù¶÷" + Wind + ", ÆøÇ³" + Storm);

            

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

    void Times()
    {
        Second += Time.deltaTime * SecondSpeed;
        TimeText.text = HourZero + Hour + ":" + MinuteZero + Minute;

        if (Second >= 60.0f)
        {
            Minute += 1;
            Second = 0f;
        }

        if (Minute >= 60)
        {
            WeatherTIme += 1;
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
}
