using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;



    void Awake()
    {
        instance = this;
    }

    public AudioSource audioSource;
    public AudioClip[] audioClips;
    public void PlaySound(int ID)
    {
        audioSource.PlayOneShot(audioClips[ID]);
    }
}
