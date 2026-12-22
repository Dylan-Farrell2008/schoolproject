using UnityEngine;


public class door : MonoBehaviour
{

    public void openDoor()
    {
        Debug.Log("opening");
        moving = true;
    }

    Vector3 openPos;

    void Start()
    {
        openPos = new Vector3(0,6,0) + transform.position;
    }

    bool moving = false;
    void Update()
    {
        if(moving == true)
        {
            transform.position = Vector3.Lerp(transform.position, openPos, 10 * Time.deltaTime);
        }
    }
}
