using UnityEngine;
using UnityEngine.Events;

public class button : MonoBehaviour
{
    public UnityEvent onPress;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Crate" || other.tag == "Player")
        {
            onPress.Invoke();
        }
    }
}
