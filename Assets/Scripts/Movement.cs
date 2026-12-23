using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    private Vector2 moveDir;
    public float speed = 6.0f;
    public Rigidbody2D rb;
    public bool entered;
    private float timeElapsed = 0.0f;
    //IM USING OLD INPUT MANAGER BECAUSE THE NEW ONE IS AWFUL
    void Update()
    {
        if(entered)
        {
            timeElapsed += Time.deltaTime;
            if(timeElapsed >= 0.1f)
            {
                entered = false;
                timeElapsed = 0.0f;
            };
        };

        if (Input.GetKey("escape"))
        {
            Application.Quit();
        };

        moveDir = new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
        moveDir = new Vector2(moveDir.x * speed,moveDir.y * speed);
        moveDir = moveDir * Time.deltaTime;
    }

    private void FixedUpdate()
    {

        rb.linearVelocity = moveDir;
    }
}
