using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine.UI;

public class GameSessionManagerCCh : MonoBehaviour
{
    public event Action<int> OnPhaseChange;
    private int phase;

    public static int Level;
   //public static BattleModePlayerData PlayerData;
    public static EndLevelData NextLevelData;

    public CanonProjectilePlayer ProjectilePlayer { get; private set; }
    
    public CameraZodiac cameraZodiac;
    public Dictionary<ZodiacSign, ZodiacView> ZodiacViews = new Dictionary<ZodiacSign, ZodiacView>();

    private MyDataWindow myDataWindow;

    public void Init()
    {
        cameraZodiac = FindFirstObjectByType<CameraZodiac>();

        ZodiacViews.Clear();
        ZodiacView[] zodiacViews = FindObjectsByType<ZodiacView>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (var item in zodiacViews)
        {
            ZodiacViews.Add(item.Sign, item);
        }

        myDataWindow = FindFirstObjectByType<MyDataWindow>(FindObjectsInactive.Include);

        StartCoroutine(GameRoutine());
    }

    private IEnumerator GameRoutine()
    {
        Image fullBlack = GameObject.Find("FullBlack").GetComponent<Image>();
        fullBlack.color = Color.black;

        yield return new WaitForSeconds(0.5f);

        yield return fullBlack.DOColor(Color.clear, 1.5f).WaitForCompletion();

        StartCoroutine(CameraLookSign(ZodiacPredictionProvider.GetPlayerSign()));
    }

    public IEnumerator CameraLookSign(ZodiacSign sign)
    {
        ZodiacView zodiacView = ZodiacViews[sign];
        
        yield return StartCoroutine(cameraZodiac.CameraLookPoint(zodiacView.transform.position, true));

        SelectSign(sign);
    }    

    public void SelectSign (ZodiacSign sign)
    {
        foreach (var item in ZodiacViews.Values)
        {
            item.View(item.Sign == sign);
        }

        FindFirstObjectByType<ChoicePrediction>(FindObjectsInactive.Include).Open();
    }

    public IEnumerator OpenLoverWindow()
    {
        myDataWindow.Open();

        myDataWindow.OnSetDateDay += SetDayLover;
        myDataWindow.OnSetDateMounth += SetMounthLover;
        
        yield return new WaitWhile(() => myDataWindow.IsOpen);

        myDataWindow.OnSetDateDay -= SetDayLover;
        myDataWindow.OnSetDateMounth -= SetMounthLover;
    }

    private void SetMounthLover(int value)
    {
        ZodiacPredictionProvider.SetLoverMounth(value);
    }

    private void SetDayLover(int value)
    {
        ZodiacPredictionProvider.SetLoverDays(value);
    }
}

public class EndLevelData
{
    public int maxSteps;
    public int avilibleBoxes;
    public int unlcokBoxes;
    public int money;

    public EndLevelData(int maxSteps, int avilibleBoxes, int unlcokBoxes, int money)
    {
        this.maxSteps = maxSteps;
        this.avilibleBoxes = avilibleBoxes;
        this.unlcokBoxes = unlcokBoxes;
        this.money = money;
    }
}