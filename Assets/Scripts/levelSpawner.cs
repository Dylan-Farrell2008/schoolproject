using UnityEngine;

public class levelSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float size = 5;
    public GameObject[] segments;

    void Start()
    {
        spawnLevel();
    }


    void cleanLevel()
    {
        GameObject[] objectList = GameObject.FindGameObjectsWithTag("Segment");
        for(int x = 0; x < objectList.Length; x++)
        {
            Destroy(objectList[x]);
        }
    }

    void spawnLevel()
    {
        for(int x = 0; x < size;x++)
        {
            GameObject newSeg = Instantiate(
            segments[Random.Range(0, segments.Length)],
            new Vector3(transform.position.x + x * 10, transform.position.y, transform.position.z),
            transform.rotation
            );
        }
    }

    public void resetLevel()
    {
        GameObject.FindGameObjectWithTag("Player").transform.position = new Vector3(
        transform.position.x - 5.0f,
        transform.position.y,
        transform.position.z
        );
        cleanLevel();
        spawnLevel();
        GameObject[] objectList = GameObject.FindGameObjectsWithTag("Portal");
        for(int x = 0; x < objectList.Length; x++)
        {
            GameObject obj = objectList[x];
            Destroy(obj);
        };
    }
}
