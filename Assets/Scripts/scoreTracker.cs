using UnityEngine;
using TMPro;
public class scoreTracker : MonoBehaviour
{
    private int score = 0;
    public GameObject text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void updateScore(int adding)
    {
        score += adding;
        text.GetComponent<TextMeshPro>().text = "Score + " + adding.ToString();
    }
}
