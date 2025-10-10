using UnityEditorInternal;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float horizontalInput;
    private float verticalInput;
    private float speed = 5;


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector2.up * Time.deltaTime * speed * horizontalInput);
        verticalInput = Input.GetAxis("Vertical");
        transform.Translate(Vector2.left * Time.deltaTime * speed * verticalInput);

        StopPlayerMovementCamaraBorder();

    }

    public void StopPlayerMovementCamaraBorder()
    {
        if (transform.position.y > 3.73f)
        {
            transform.position = new Vector2(transform.position.x, 3.73f);
        }

        if (transform.position.y < -3.73f)
        {
            transform.position = new Vector2(transform.position.x, -3.73f);
        }

        if (transform.position.x > 7.86f)
        {
            transform.position = new Vector2(7.86f, transform.position.y);
        }
        if (transform.position.x < -8.35f)
        {
            transform.position = new Vector2(-8.35f, transform.position.y);
        }
    }
}
