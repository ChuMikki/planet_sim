using UnityEngine;
using UnityEngine.UIElements;

public class myphys : MonoBehaviour
{
    public Vector2 Gravity;
    Vector2 Normal;
    public float Mass;

    Vector2 acceleration;
    Vector2 velocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        acceleration = Gravity + Normal;
        velocity = velocity + acceleration * Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            velocity = new Vector2(0, 5);
        }

        Vector2 displacement = velocity * Time.deltaTime;
        Vector3 newPos = gameObject.transform.position + new Vector3(displacement.x, displacement.y, 0);
        gameObject.transform.position = newPos;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Normal = -Gravity;
        velocity = new Vector2(0, 0);
        Debug.Log("collision !!!");
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Normal = new Vector2(0, 0);
    }
}

