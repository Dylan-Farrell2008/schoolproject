using UnityEngine;
using UnityEngine.Events;

public class finish : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public UnityEvent resetLevel;
    public UnityEvent addScore;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            addScore.Invoke();
            resetLevel.Invoke();
        };
    }
}
