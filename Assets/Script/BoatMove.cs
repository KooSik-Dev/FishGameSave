using System;
using UnityEngine;

public class BoatMove : MonoBehaviour
{

    private float BoatSpeed = 20f;
    private float BoatSpinSpeed = 60f;

    void Start()
    {

    }


    void Update()
    {
        BoatMoves();
    }

    public void BoatMoves()
    {
        float Xmove = Input.GetAxisRaw("Horizontal");
        float Zmove = Input.GetAxis("Vertical");

        Vector3 ZmovePlayer = new Vector3(-Zmove * BoatSpeed * Time.deltaTime, 0, 0);
        transform.Translate(ZmovePlayer);

        float y = Input.GetAxisRaw("Horizontal");
        transform.Rotate(0, Xmove * BoatSpinSpeed * Time.deltaTime, 0);
    }
}
