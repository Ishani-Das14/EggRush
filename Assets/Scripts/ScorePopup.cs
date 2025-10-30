using UnityEngine;
using TMPro;

public class ScorePopup : MonoBehaviour
{
    public float moveSpeed = 1f;       // how fast it moves up
    public float fadeSpeed = 1.5f;     // how fast it disappears
    private TMP_Text text;
    private Color startColor;

    void Start()
    {
        text = GetComponent<TMP_Text>();
        startColor = text.color;
        Destroy(gameObject, 1.5f); // destroy after 1.5 sec
    }

    void Update()
    {
        // move upward
        transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);

        // fade out gradually
        startColor.a -= fadeSpeed * Time.deltaTime;
        text.color = startColor;
    }

    public void SetText(string value)
    {
        if (text == null) text = GetComponent<TMP_Text>();
        text.text = value;
    }
}
