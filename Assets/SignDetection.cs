using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SignDetection : MonoBehaviour
{
    public int correctDetectionCountNeeded = 4; // Number of correct detections needed
    private int correctDetectionCount = 0; // Counter for correct detections
    public GameObject Accepted; // Reference to the Accepted GameObject
    public GameObject Indicator; // Reference to the Indicator GameObject
    private string Scount;

    private LetterSequenceManager sequenceManager;
    private Progresscount ProgressManager;// Reference to the LetterSequenceManager script

    private void Start()
    {
        // Disable the Accepted GameObject initially
        Accepted.SetActive(false);
        // Find and store a reference to the LetterSequenceManager script
        sequenceManager = FindObjectOfType<LetterSequenceManager>();
        ProgressManager = FindObjectOfType<Progresscount>();
        if (sequenceManager == null)
        {
            Debug.LogError("LetterSequenceManager not found in the scene!");
        }
    }

    // Method to handle successful sign detection
    public void OnSignDetected()
    {
            correctDetectionCount++;
            Scount = correctDetectionCount.ToString();
        if (Scount == "1" && ProgressManager.Done.gameObject.activeSelf)
        {
            ProgressManager.Done.gameObject.SetActive(false);
            ProgressManager.CountText.enabled = true;
        }
        // Increment the correct detection count
        ProgressManager.SetCount(Scount);
            // Increment the radial progress by 0.25
            ProgressManager.SetProgress();
            if (correctDetectionCount == correctDetectionCountNeeded)
            {
                Accepted.SetActive(true);
                Indicator.SetActive(false);
                correctDetectionCount = 0;
                ProgressManager.ClearBar();
                Debug.Log("Accepted indicator activated!");
                sequenceManager.CheckAcceptedIndicator(Accepted);
                Destroy(Indicator);
            }
        
    }
}
