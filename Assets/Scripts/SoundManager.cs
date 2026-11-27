using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioMixer audioMixer;

    public void PlaySound (SoundEffectScriptableObject sound, float pitch)
    {
        if(sound.ChoiceIsRandom)
        {
            int chosenAudioClip = Random.Range(0, sound.AudioClips.Count - 1);
            float pitchRandomization = Random.Range(0.8f,1.2f);
            float newPitch = sound.PitchMultipliers[chosenAudioClip] * pitch * pitchRandomization;
            SetPitch(newPitch);
            audioSource.PlayOneShot(sound.AudioClips[chosenAudioClip]);
        } 
        else
        {
            for(int i = 0; i < sound.AudioClips.Count; i++)
            {
                float pitchRandomization = Random.Range(0.8f,1.2f);
                float newPitch = sound.PitchMultipliers[i] * pitch * pitchRandomization;
                SetPitch(newPitch);
                audioSource.PlayOneShot(sound.AudioClips[i]);
            }
        }
    }

    public void SetPitch(float newPitch)
    {
        audioMixer.SetFloat("CustomPitch", newPitch);
    }
}
