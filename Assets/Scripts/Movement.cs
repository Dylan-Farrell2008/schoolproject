using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    private Vector2 moveDir;
    public float speed = 6.0f;
    public Rigidbody2D rb;

    //IM USING OLD INPUT MANAGER BECAUSE THE NEW ONE IS AWFUL
    void Update()
    {
        moveDir = new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
        moveDir = new Vector2(moveDir.x * speed,moveDir.y * speed);
        moveDir = moveDir * Time.deltaTime;
    }

    private void FixedUpdate()
    {

        rb.linearVelocity = moveDir;
    }
}
