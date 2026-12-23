using UnityEngine;
using UnityEngine.SceneManagement;
public class portals : MonoBehaviour
{

    public enum type{
        ORANGE,
        BLUE
    };

    public type colour;

    public GameObject sisterLocation;

    public void setup(int incoming)
    {
        colour = (type)incoming;
        Debug.Log(colour);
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
        GameObject[] objectList = GameObject.FindGameObjectsWithTag("Portal");
        Debug.Log(objectList);
        for(int x = 0; x < objectList.Length; x++)
        {
            GameObject obj = objectList[x];
            if(obj == this.gameObject)
            {
                continue;
            }
            if(obj.GetComponent<portals>().colour == colour)
            {
                Destroy(obj);
            }

            if(obj.GetComponent<portals>().colour != colour)
            {
                sisterLocation = obj;
                obj.GetComponent<portals>().sisterLocation = this.gameObject;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            Movement comp = other.GetComponent<Movement>();
            if(comp.entered == true)
            {
                return;
            }
            comp.entered = true;
            other.transform.position = sisterLocation.transform.position;
        }
    }
}
