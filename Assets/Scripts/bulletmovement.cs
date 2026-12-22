using UnityEngine;

public class bulletmovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    enum type{
        ORANGE,
        BLUE
    };

    type colour;

    void FixedUpdate()
    {
        Vector3 moveDir = new Vector3(0,1,0) * Time.deltaTime;
        transform.Translate(moveDir);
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
        Debug.Log("destroy");
    }
}
