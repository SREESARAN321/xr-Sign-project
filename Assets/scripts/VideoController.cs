using UnityEngine;
using UnityEngine.Video;
using System.Collections.Generic;

public class VideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public Dictionary<Vector2, GameObject> timeStampRangeToObject; // Dictionary to map timestamp ranges to "done" objects
    public Vector2[] timeStampRanges; // Array of timestamp ranges (in seconds) where each segment of the video should play
    private int currentRangeIndex = 0;
    private float rangeStartTime;
    private float rangeEndTime;
    public GameObject[] doneObjects; // Array of "done" objects associated with each range

    void Start()
    {
        // Initialize the dictionary and assign timestamp ranges to "done" objects
        InitializeTimeStampRangeToObject();

        // Start playing the video
        videoPlayer.Play();
        SetVideoToCurrentRange();
    }

    void Update()
    {
        // Check if the video playback reaches the end of the current timestamp range
        if (Time.time >= rangeEndTime && videoPlayer.isPlaying)
        {
            // Move to the next range if the associated done object is active
            if (IsDoneObjectActive(timeStampRanges[currentRangeIndex]))
            {
                MoveToNextRange();
            }
            // Otherwise, restart the current range
            else
            {
                RestartCurrentRange();
            }
        }
    }

    void InitializeTimeStampRangeToObject()
    {
        // Initialize the dictionary
        timeStampRangeToObject = new Dictionary<Vector2, GameObject>();

        // Check if timeStampRanges and doneObjects have the same length
        if (timeStampRanges.Length != doneObjects.Length)
        {
            Debug.LogError("timeStampRanges and doneObjects arrays must have the same length.");
            return;
        }

        // Assign timestamp ranges to "done" objects
        for (int i = 0; i < timeStampRanges.Length; i++)
        {
            timeStampRangeToObject.Add(timeStampRanges[i], doneObjects[i]);
        }
    }

    void MoveToNextRange()
    {
        // Move to the next timestamp range
        currentRangeIndex = (currentRangeIndex + 1) % timeStampRanges.Length;
        // Set video to the current timestamp range
        SetVideoToCurrentRange();
    }

    void RestartCurrentRange()
    {
        // Restart the current timestamp range
        videoPlayer.time = timeStampRanges[currentRangeIndex].x;
        rangeStartTime = Time.time;
        rangeEndTime = rangeStartTime + (timeStampRanges[currentRangeIndex].y - timeStampRanges[currentRangeIndex].x);
    }

    // Method to set the video playback to the current timestamp range
    void SetVideoToCurrentRange()
    {
        videoPlayer.time = timeStampRanges[currentRangeIndex].x;
        rangeStartTime = Time.time;
        rangeEndTime = rangeStartTime + (timeStampRanges[currentRangeIndex].y - timeStampRanges[currentRangeIndex].x);
    }

    // Check if the associated done object for the current range is active
    bool IsDoneObjectActive(Vector2 range)
    {
        if (timeStampRangeToObject.ContainsKey(range))
        {
            GameObject doneObject = timeStampRangeToObject[range];
            if (doneObject != null)
            {
                return doneObject.activeSelf;
            }
        }
        return false;
    }
}
