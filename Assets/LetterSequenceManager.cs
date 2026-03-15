using UnityEngine;

public class LetterSequenceManager : MonoBehaviour
{
    public GameObject[] canvasLetters; // Array of GameObjects representing each canvas letter
    private int currentLetterIndex = 0; // Index of the currently active canvas letter

    // Method to initialize the letter sequence
    void Start()
    {
        for (int i = 1; i < canvasLetters.Length; i++)
        {
            canvasLetters[i].gameObject.SetActive(false);
        }
    }

    // Method to check the Accepted indicator for the current canvas letter
    public void CheckAcceptedIndicator(GameObject Accepted)
    {
        if (currentLetterIndex >= 0 && currentLetterIndex < canvasLetters.Length)
        {
            // Get the SignDetection component of the current canvas letter
            SignDetection signDetection = canvasLetters[currentLetterIndex].GetComponent<SignDetection>();

            // Check if Accepted is enabled for the current canvas letter
            if (Accepted.activeSelf)
            {
                // Move to the next letter if Accepted is enabled
                MoveToNextLetter();
            }
            else
            {
                Debug.Log("User not yet completed");
            }
        }
        else
        {
            Debug.LogError("Invalid current letter index: " + currentLetterIndex);
        }
    }

    // Method to move to the next letter
    private void MoveToNextLetter()
    {
        // Move to the next letter index
        currentLetterIndex++;

        // Check if all canvas letters have been completed
        if (currentLetterIndex < canvasLetters.Length)
        {
            // Enable the game object for the next canvas letter
            canvasLetters[currentLetterIndex].SetActive(true);
        }
        else
        {
            Debug.Log("All canvas letters completed!");
            // You can perform any necessary actions here when all canvas letters have been completed
        }
    }
}
