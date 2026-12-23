using UnityEngine;

public class bulletmovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    float timeAlive = 0.0f;

    enum type{
        ORANGE,
        BLUE
    };

    public GameObject portal;
    type colour;
    public float speed = 5.0f;

    void FixedUpdate()
    {
        Vector3 moveDir = new Vector3(0,1 * speed,0) * Time.deltaTime;
        transform.Translate(moveDir);
        timeAlive += Time.deltaTime;
        if(timeAlive >= 10.0)
        {
            Destroy(this.gameObject);
        };
    }
    public void portalType(int colourI)
    {
        colour = (type)colourI;
        switch(colour)
        {
            case type.ORANGE:
                Debug.Log("orange");
                GetComponent<SpriteRenderer>().color = Color.orange;
                break;
            case type.BLUE:
                Debug.Log("blue");
                GetComponent<SpriteRenderer>().color = Color.blue;
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Block" | other.tag == "Crate")
        {
            Destroy(this.gameObject);
            return;
        }
        if(other.tag == "Wall")
        {
            int intVal = (int)colour;
            GameObject newPortal = Instantiate(portal, transform.position, transform.rotation);
            newPortal.GetComponent<portals>().setup(intVal);
            Destroy(this.gameObject);
        }

    }
}
