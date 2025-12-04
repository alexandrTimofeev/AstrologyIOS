using DG.Tweening;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class GameEntryMenuCCh : GameEntryMenu
{
    public static ZodiacPredictionProvider PredictionProvider;

    public override void Init()
    {
        base.Init();
        Debug.Log("GameEntryMenuChR Init");

        InterfaceManager.Init();

        InterfaceManager.BarMediator.ShowForID("Best", LeaderBoard.GetBestScore());
        InterfaceManager.BarMediator.ShowForID("MaxLevel", PlayerPrefs.GetInt("MaxLevel", 0));

        PredictionProvider = new ZodiacPredictionProvider(Resources.Load<ZodiacGlobalData>("ZodiacGlobalData"));
        MyDataWindow myDataWindow = Object.FindFirstObjectByType<MyDataWindow>();
        myDataWindow.OnSetDateDay += SetDay;
        myDataWindow.OnSetDateMounth += SetMounth;

        InterfaceManager.OnClickCommand += ClickCommandMenu;
    }

    private void SetMounth(int value)
    {
        ZodiacPredictionProvider.SetPlayerMounth(value);
    }

    private void SetDay(int value)
    {
        ZodiacPredictionProvider.SetPlayerDays(value);
    }

    private void ClickCommandMenu(InterfaceComand comand)
    {
        switch (comand)
        {
            case InterfaceComand.PlayGame:
                UnityEngine.UI.Image fullBlack = UnityEngine.GameObject.Find("FullBlack").GetComponent<UnityEngine.UI.Image>();
                fullBlack.DOColor(Color.black, 1.5f).OnComplete(() => GameSceneManager.LoadGame());               
                break;
            default:
                break;
        }
    }
}

public static class IQSystem
{
    public static bool IsIntcraceAnim;

    public static void IncraceIQ()
    {
        int iq = GetIQ();
        SetIQ(iq + Random.Range(1, 3));
        IsIntcraceAnim = true;
        PlayerPrefs.SetInt("IsSeeIQ", 1);
    }

    public static int GetIQ()
    {
        return PlayerPrefs.GetInt("IQ", 99);
    }

    private static void SetIQ(int iq)
    {
        PlayerPrefs.SetInt("IQ", iq);
    }
}
 