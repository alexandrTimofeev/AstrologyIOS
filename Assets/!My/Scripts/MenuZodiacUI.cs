using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuZodiacUI : MonoBehaviour
{
    [SerializeField] private Image zodiacSprite;
    [SerializeField] private TextMeshProUGUI textDay;
    [SerializeField] private TextMeshProUGUI textMonth;
    [SerializeField] private TextMeshProUGUI textSign;
    [SerializeField] private Button buttonPredition;
    [SerializeField] private Button buttonMyData;

    [Space]
    [SerializeField] private Color needPredictionColor;
    [SerializeField] private Color notPredictionColor;

    private void Start()
    {
        UpdateDate();
        FindFirstObjectByType<MyDataWindow>(FindObjectsInactive.Include).OnChangeDate += UpdateDate;
    }

    private void UpdateDate()
    {
        ZodiacSignData zodiacData = GameEntryMenuCCh.PredictionProvider.GetSignData(ZodiacPredictionProvider.GetPlayerSign());
        zodiacSprite.sprite = zodiacData.spriteSign;
        textDay.text = ZodiacPredictionProvider.GetPlayerDays().ToString();
        textMonth.text = ZodiacPredictionProvider.GetPlayerMonth().ToString();
        ZodiacSign zodiacSign = ZodiacPredictionProvider.GetPlayerSign();
        textSign.text = zodiacSign.ToString();

        buttonPredition.interactable = zodiacSign != ZodiacSign.None;
        TextMeshProUGUI tmpStart = buttonPredition.GetComponentInChildren<TextMeshProUGUI>();
        TextMeshProUGUI tmpData = buttonMyData.GetComponentInChildren<TextMeshProUGUI>();

        tmpStart.DOKill();
        tmpData.DOKill();
        if (zodiacSign != ZodiacSign.None && ZodiacPredictionProvider.NeedAnyPredictionTody())
        {
            tmpStart.color = notPredictionColor;
            tmpStart.DOColor(needPredictionColor, 1.2f).SetLoops(-1, LoopType.Yoyo);
            tmpData.color = notPredictionColor;
        }
        else
        {
            if (zodiacSign == ZodiacSign.None)
            {
                tmpStart.color = Color.gray;
                tmpData.color = notPredictionColor;
                tmpData.DOColor(needPredictionColor, 1.2f).SetLoops(-1, LoopType.Yoyo);
            }
            else
            {
                tmpStart.color = notPredictionColor;
                tmpData.color = notPredictionColor;
            }
        }

        //Debug.Log($"UpdateDate {ZodiacPredictionProvider.GetPlayerDays()} {ZodiacPredictionProvider.GetPlayerMonth()}");
    }
}
