using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class ZodiacPredictionProvider
{
    private ZodiacGlobalData _data;

    public static ZodiacPredictionProvider instance;

    public static ZodiacGlobalData Data => instance._data;

    public ZodiacPredictionProvider(ZodiacGlobalData data)
    {
        instance = this;
        _data = data;
    }

    public string GetPrediction(string ID, int[] parameters, bool canBad, out bool isBad, string prefix = "")
    {
        // Определяем итоговый ID
        string finalID = ID;
        isBad = false;

        if (canBad)
        {
            // Детерминированный шанс (15%)
            int seed = GetDeterministicHash(ID, parameters, 99991);
            UnityEngine.Random.InitState(seed);

            bool chooseBad = UnityEngine.Random.Range(0f, 1f) <= 0.15f;

            if (chooseBad)
            {
                finalID = ID + "_Bad";
                isBad = true;
            }
            else
            {
                finalID = ID + "_Good";
                isBad = false;
            }
        }

        // Получаем пресет
        ZodiacDataPreset preset = _data.zodiacDataPresets.FirstOrDefault(x => x.ID == finalID);
        if (preset == null || preset.Lines == null || preset.Lines.Length == 0)
        {
            isBad = false;
            return "Нет данных.";
        }

        // Детерминированный выбор строки
        int lineSeed = GetDeterministicHash(finalID, parameters, preset.Lines.Length);
        UnityEngine.Random.InitState(lineSeed);
        int index = UnityEngine.Random.Range(0, preset.Lines.Length);

        return prefix + preset.Lines[index];
    }

    private int GetDeterministicHash(string id, int[] parameters, int mod)
    {
        unchecked
        {
            int hash = id.GetHashCode();

            if (parameters != null)
                for (int i = 0; i < parameters.Length; i++)
                    hash = hash * 31 + parameters[i].GetHashCode();

            hash = Math.Abs(hash);
            return mod > 0 ? hash % mod : hash;
        }
    }

    public int[] GetPlayerParametrs(PredictionBehviourType behaviour)
    {
        List<int> list = new List<int>();
        list.Add(GetPlayerDays());
        list.Add(GetPlayerMonth());
        if (behaviour == PredictionBehviourType.SetLoverDate)
        {
            list.Add(GetLoverDays());
            list.Add(GetLoverMonth());
        }
        else
        {
            list.Add(DateTime.Now.Day);
            list.Add(DateTime.Now.Month);
        }

        return list.ToArray();
    }

    public static ZodiacSign GetPlayerSign()
    {
        int day = GetPlayerDays();
        int month = GetPlayerMonth();
        return GetSignAtDate(day, month);
    }
    public static ZodiacSign GetLoverSign()
    {
        int day = GetLoverDays();
        int month = GetLoverMonth();
        return GetSignAtDate(day, month);
    }

    public static ZodiacSign GetSignAtDate(int day, int month)
    {
        if (day <= 0 || month <= 0)
            return ZodiacSign.None;

        switch (month)
        {
            case 1:
                return (day <= 19) ? ZodiacSign.Capricorn : ZodiacSign.Aquarius;
            case 2:
                return (day <= 18) ? ZodiacSign.Aquarius : ZodiacSign.Pisces;
            case 3:
                return (day <= 20) ? ZodiacSign.Pisces : ZodiacSign.Aries;
            case 4:
                return (day <= 19) ? ZodiacSign.Aries : ZodiacSign.Taurus;
            case 5:
                return (day <= 20) ? ZodiacSign.Taurus : ZodiacSign.Gemini;
            case 6:
                return (day <= 20) ? ZodiacSign.Gemini : ZodiacSign.Cancer;
            case 7:
                return (day <= 22) ? ZodiacSign.Cancer : ZodiacSign.Leo;
            case 8:
                return (day <= 22) ? ZodiacSign.Leo : ZodiacSign.Virgo;
            case 9:
                return (day <= 22) ? ZodiacSign.Virgo : ZodiacSign.Libra;
            case 10:
                return (day <= 22) ? ZodiacSign.Libra : ZodiacSign.Scorpio;
            case 11:
                return (day <= 21) ? ZodiacSign.Scorpio : ZodiacSign.Sagittarius;
            case 12:
                return (day <= 21) ? ZodiacSign.Sagittarius : ZodiacSign.Capricorn;
            default:
                return ZodiacSign.None;
        }
    }

    public ZodiacSignData GetSignData(ZodiacSign zodiacSign)
    {
        foreach (var signData in _data.SignData)
        {
            if (signData.zodiacSign == zodiacSign)
                return signData;
        }
        return _data.SignData[0];
    }

    public static int GetPlayerDays()
    {
        return PlayerPrefs.GetInt("PlayerDay");
    }

    public static int GetPlayerMonth()
    {
        return PlayerPrefs.GetInt("PlayerMonth");
    }

    private static int GetLoverDays()
    {
        return PlayerPrefs.GetInt("LoverDay", 1);
    }

    private static int GetLoverMonth()
    {
        return PlayerPrefs.GetInt("LoverMonth", 1);
    }

    public static void SetPlayerDays(int value)
    {
        PlayerPrefs.SetInt("PlayerDay", value);
    }

    public static void SetPlayerMounth(int value)
    {
        PlayerPrefs.SetInt("PlayerMonth", value);
    }

    public static void SetLoverDays(int value)
    {
        PlayerPrefs.SetInt("LoverDay", value);
    }

    public static void SetLoverMounth(int value)
    {
        PlayerPrefs.SetInt("LoverMonth", value);
    }

    public static bool NeedAnyPredictionTody()
    {
        foreach (var preset in instance._data.zodiacDataPresets)
        {
            if (NeedPredictionTodyID(preset.ID))            
                return true;            
        }
        return false;
    }

    public static ZodiacDataPreset GetZodiacDataPreset(string id)
    {
        foreach (var preset in instance._data.zodiacDataPresets)
        {
            if (preset.ID == id)
                return preset;
        }
        return null;
    }

    private static string GetStringLinePlayerParametrs(string idPreset)
    {
        ZodiacDataPreset dataPreset = GetZodiacDataPreset(idPreset);
        string dataS = "";
        int[] dataInt = instance.GetPlayerParametrs(dataPreset.Behviour);
        foreach (var d in dataInt)
            dataS += $"{d}_";
        return dataS;
    }

    public static bool NeedPredictionTodyID(string id)
    {
        return PlayerPrefs.GetString($"LastPrediction_{id}", "none") != GetStringLinePlayerParametrs(id);
    }

    public static void MarkPredictionTodyID(string id)
    {
        PlayerPrefs.SetString($"LastPrediction_{id}", GetStringLinePlayerParametrs(id));
    }
}