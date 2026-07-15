using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private Rigidbody rb;
    private float PlayerSpeed = 10f;
    private float PlayerSpin = 100f;

    private float JumpPower = 10f;
    private float JumpTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        PlayerMoves();
        PlayerJumps();
    }

    void PlayerMoves()
    {
        float rotationInput = Input.GetAxisRaw("Horizontal");
        float moveInput = Input.GetAxisRaw("Vertical");

        transform.Rotate(0f, rotationInput * PlayerSpin * Time.deltaTime, 0f);


        Vector3 moveDirection = new Vector3(0, 0, moveInput) * PlayerSpeed * Time.deltaTime;
        transform.Translate(moveDirection, Space.Self);
    }

    public void PlayerJumps()
    {
        if (JumpTime < 1f)
        {
            JumpTime += Time.deltaTime;
        }
        else
        {
            JumpTime = 1f;
        }


        if (JumpTime >= 1f)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                rb.AddForce(Vector3.up * JumpPower, ForceMode.Impulse);
                JumpTime = 0f;
            }
        }
    }
}
