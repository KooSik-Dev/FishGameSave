using UnityEngine;

public class BoatMove : MonoBehaviour
{
    private Vector3 startPosition;
    private Vector3 endPosition;
    private float timer = 0f;
    bool move = false;
    void Start()
    {

    }


    void Update()
    {
        if (move)
        {
            transform.position = Vector3.Lerp(startPosition, endPosition, timer);
            if (timer >= 3f)
                timer = 3f;
            else
                timer += Time.deltaTime;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.transform.parent = transform;
            collision.gameObject.transform.localPosition = new Vector3(0, 0.5f, 0);
            startPosition = transform.position;
            endPosition = new Vector3(123f, 59.2400017f, 53f);
            move = true;
        }
    }
}
