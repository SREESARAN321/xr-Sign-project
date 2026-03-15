using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Progresscount : MonoBehaviour
{
    // Declare the ProgressBar variable
    public Image ProgressBar;
    public TMP_Text CountText;
    public   Image Done;
    public ParticleSystem effect;

    void Start()
    {
        // Get the Image component attached to the GameObject this script is attached to
        ProgressBar = GetComponent<Image>();
        ProgressBar.fillAmount = 0;
        Done.gameObject.SetActive(false);   
    }

    public void SetProgress()
    {
        // Set the fillAmount of the ProgressBar
        ProgressBar.fillAmount+= 0.25f;
    }
    public void SetCount(string Count)
    {
        if(Count == "4")
        {
            Done.gameObject.SetActive(true);
            effect.Play();
            CountText.enabled = false;
        }
        else
        {
            CountText.text = Count;
        }
    }
    public void ClearBar()
    {
        ProgressBar.fillAmount = 0;
    }
}
