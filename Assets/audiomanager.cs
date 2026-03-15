using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class audiomanager : MonoBehaviour
{
    [SerializeField] AudioSource musicsource;

    public AudioClip Background;
    private void Start()
    {
        musicsource.clip = Background;
        musicsource.Play();
    }
}
