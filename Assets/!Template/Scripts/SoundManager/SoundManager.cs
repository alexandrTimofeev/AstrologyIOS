using System;
using UnityEngine;
using System.Collections.Generic;

public enum UiSfxType { ClickOpen, ClickClose, NonInteract }
public static class SoundManager
{
    private static List<AudioSource> sourcesUI = new List<AudioSource>();

    public static void Init()
    {
        sourcesUI.Clear();
    }

    public static AudioSource GetAvilibleAudioSourceUI()
    {
        // 1. »щем свободный источник
        for (int i = 0; i < sourcesUI.Count; i++)
        {
            if (!sourcesUI[i].isPlaying)
            {
                return sourcesUI[i];
            }
        }

        // 2. Ќет свободных Ч создаЄм новый
        return CreateNewUISource();
    }

    private static AudioSource CreateNewUISource()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            Debug.LogError("Camera.main not found for SoundManager");
            return null;
        }

        GameObject go = new GameObject("UI_AudioSource");
        go.transform.position = cam.transform.position;

        AudioSource source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f; // UI Ч всегда 2D звук
        source.outputAudioMixerGroup = GameSettings.GlobalMixer.FindMatchingGroups("Master")[0];

        sourcesUI.Add(source);
        return source;
    }

    public static void PlayInterfaceSFX(UiSfxType sfxType)
    {
        switch (sfxType)
        {
            case UiSfxType.ClickOpen:
                PlayInterfaceSFX(SFXGlobalData.InstanceGlobal.StandardClickOpen);
                break;
            case UiSfxType.ClickClose:
                PlayInterfaceSFX(SFXGlobalData.InstanceGlobal.StandardClickClose);
                break;
            case UiSfxType.NonInteract:
                PlayInterfaceSFX(SFXGlobalData.InstanceGlobal.StandardClickNonInteract);
                break;
            default:
                break;
        }
    }

    public static void PlayInterfaceSFX(string ID)
    {
        SFXPlayPreset playPreset = SFXGlobalData.InstanceGlobal.GetAtID(ID);
        PlayInterfaceSFX(playPreset);
    }

    public static void PlayInterfaceSFX(SFXPlayPreset presetClick)
    {
        AudioSource source = GetAvilibleAudioSourceUI();
        presetClick.ApplyToSource(source);
        source.PlayOneShot(presetClick.clip);
    }
}
