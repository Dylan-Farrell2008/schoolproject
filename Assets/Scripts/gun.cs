using UnityEngine;

public class gun : MonoBehaviour
{
    public Camera cam;
    private Vector2 mousepos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = -cam.transform.position.z;

        mousepos = cam.ScreenToWorldPoint(mouseScreenPos);

        Vector2 lookDir = mousepos - new Vector2(transform.position.x, transform.position.y);
        Debug.Log(mousepos);
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        transform.eulerAngles = new Vector3(0,0,angle);
    }
}
