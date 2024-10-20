using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayMusicOnButtonClick : MonoBehaviour
{
    public Button yourButton; // Assign the Button in the Inspector
    public AudioSource audioSource; // Assign the AudioSource in the Inspector

    void Start()
    {
        // Make sure the Button and AudioSource are assigned
        if (yourButton != null && audioSource != null)
        {
            // Add a listener to the button to call the ToggleMusic method when clicked
            yourButton.onClick.AddListener(ToggleMusic);

            // Ensure audio is not playing on start
            audioSource.Stop();
        }
        else
        {
            Debug.LogError("Button or AudioSource is not assigned!");
        }
    }

    void ToggleMusic()
    {
        // Toggle the audio playback state
        if (audioSource != null)
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
            else
            {
                audioSource.Play();
            }
        }
        else
        {
            Debug.LogError("AudioSource is not assigned!");
        }
    }
}

