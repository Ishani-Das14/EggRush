using UnityEngine;
using TMPro;

public class ScorePopup_2 : MonoBehaviour
{
    public float moveSpeed = 1f;       // how fast it moves upward
    public float fadeSpeed = 1.5f;     // how quickly it fades
    private TMP_Text text;
    private Color startColor;

    void Start()
    {
        text = GetComponent<TMP_Text>();
        startColor = text.color;
        Destroy(gameObject, 1.5f); // remove after 1.5 seconds
    }

    void Update()
    {
        // move upwards smoothly
        transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);

        // fade away gradually
        startColor.a -= fadeSpeed * Time.deltaTime;
        text.color = startColor;
    }

    // set popup text dynamically
    public void SetText(string value)
    {
        if (text == null) text = GetComponent<TMP_Text>();
        text.text = value;
    }
}
