using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundEffectScriptableObject", menuName = "Scriptable Objects/SoundEffectScriptableObject")]
public class SoundEffectScriptableObject : ScriptableObject
{
    public List<AudioClip> AudioClips;

    [Header("It plays all of them at once if false\n")]
    public bool ChoiceIsRandom;

    [Header("Multipliers (Make sure to set to 1 as default)\n")]

    public List<float> VolumeMultipliers;
    public List<float> PitchMultipliers;



}
