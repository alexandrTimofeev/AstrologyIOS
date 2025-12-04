using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChoicePrediction : MonoBehaviour
{
    [SerializeField] private Button[] buttons;
    [SerializeField] private string[] ids;

    [Space]
    [SerializeField] private Color needPredictionColor;
    [SerializeField] private Color notPredictionColor;

    private MessageWindow messageWindow;

    private void Start()
    {
        messageWindow = FindFirstObjectByType<MessageWindow>(FindObjectsInactive.Include);
        messageWindow.OnClose += Open;

        for (int i = 0; i < buttons.Length; i++)
        {
            int n = i;
            buttons[i].onClick.AddListener(() => Click(n));
        }
    }

    public void Open()
    {
        gameObject.SetActive(true);
        StartCoroutine(OpenProcess());
    }

    private IEnumerator OpenProcess()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            Button button = buttons[i];
            button.gameObject.SetActive(false);

            TextMeshProUGUI textMeshProUGUI = button.GetComponentInChildren<TextMeshProUGUI>();

            textMeshProUGUI.DOKill();
            if (ZodiacPredictionProvider.NeedPredictionTodyID(ids[i]))
            {
                textMeshProUGUI.color = notPredictionColor;
                textMeshProUGUI.DOColor(needPredictionColor, UnityEngine.Random.Range(1f, 1.5f)).SetLoops(-1, LoopType.Yoyo);
            }
            else
            {
                textMeshProUGUI.color = notPredictionColor;
            }
        }

        foreach (var button in buttons)
        {
            button.gameObject.SetActive(true);
            SoundManager.PlayInterfaceSFX("CreateButton");
            yield return new WaitForSeconds(0.4f);
        }
    }

    private void Click(int n)
    {
        StartCoroutine(ClickProcess(ZodiacPredictionProvider.GetZodiacDataPreset(ids[n])));
    }

    private IEnumerator ClickProcess(ZodiacDataPreset dataPreset)
    {
        foreach (var button in buttons)
        {
            button.gameObject.SetActive(false);
            SoundManager.PlayInterfaceSFX("RemoveButton");
            yield return new WaitForSeconds(0.2f);
        }

        yield return StartCoroutine(MiniGameRoutine(dataPreset.Behviour));

        string prefix = "";
        if (dataPreset.Behviour == PredictionBehviourType.SetLoverDate)
            prefix = $"Your compatibility with <color=yellow>{ZodiacPredictionProvider.GetLoverSign()}</color>:\n\n";

        messageWindow.OpenWindow(GameEntryGameplayCCh.PredictionProvider.GetPrediction(dataPreset.ID,
            GameEntryGameplayCCh.PredictionProvider.GetPlayerParametrs(dataPreset.Behviour), false, out bool isBad, prefix));
        ZodiacPredictionProvider.MarkPredictionTodyID(dataPreset.ID);
        Close();
    }

    private void Close()
    {
        gameObject.SetActive(false);
    }

    private IEnumerator MiniGameRoutine(PredictionBehviourType behviour)
    {
        switch (behviour)
        {
            case PredictionBehviourType.CardGame:
                yield break;
            case PredictionBehviourType.SetLoverDate:
                yield return GameEntryGameplayCCh.gameManager.StartCoroutine(GameEntryGameplayCCh.gameManager.OpenLoverWindow());
                yield break;
            case PredictionBehviourType.None:
                yield break;
            default:
                yield break;
        }
    }
}