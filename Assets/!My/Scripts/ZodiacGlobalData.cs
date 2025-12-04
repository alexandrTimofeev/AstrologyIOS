using System.Collections.Generic;
using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ZodiacGlobalData", menuName = "SGames/ZodiacGlobalData")]
public class ZodiacGlobalData : ScriptableObject
{
    public List<ZodiacDataPreset> zodiacDataPresets = new List<ZodiacDataPreset>();

    [Space]
    public ZodiacSignData[] SignData;
}

[Serializable]
public class ZodiacDataPreset
{
    public string ID;
    public string[] Lines;
    public PredictionBehviourType Behviour;
}

public enum PredictionBehviourType { None, CardGame, SetLoverDate }
[Serializable]
public class ZodiacSignData
{
    public ZodiacSign zodiacSign;
    public Sprite spriteSign;
}