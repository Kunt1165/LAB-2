using UnityEngine;
using UnityEngine.UI;

public class CircleCollect : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Text counterText; // Legacy UI Text
    private static int circleCount = 0;
    private static Text staticCounterText;

    private void Awake()
    {
        if (counterText == null)
        {
            counterText = GameObject.Find("CircleCounterText")?.GetComponent<Text>();
        }
        staticCounterText = counterText;

        UpdateCounterText();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            circleCount++;
            UpdateCounterText();
            Destroy(gameObject);
        }
    }

    public static void ResetCounter()
    {
        circleCount = 0;
    }

    
    public static void UpdateCounterStatic()
    {
        if (staticCounterText != null)
        {
            staticCounterText.text = "Circles: " + circleCount;
        }
    }

    private void UpdateCounterText()
    {
        if (counterText != null)
        {
            counterText.text = "Circles: " + circleCount;
        }
    }
}