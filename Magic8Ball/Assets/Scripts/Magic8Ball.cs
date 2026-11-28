using UnityEngine;
using TMPro;

public class Magic8Ball : MonoBehaviour
{
    public TextMeshProUGUI answerText;
    private string[] answers =
    {
        "Yes",
        "No",
        "Ask again later",
        "Doubtful",
        "The stars are not alligning",
        "It is certain",
        "My sources disagree",
        "The signs are saying most likely",
        "Do not count on it"
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (answerText != null)
        {
            answerText.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            answerText.enabled = true;
            int index = Random.Range(0, answers.Length);
            answerText.text = answers[index];
        }
        
    }
}
