using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class MessageWindow : MonoBehaviour
{
    [SerializeField] private Image imageRect;
    [SerializeField] private TextMeshProUGUI textMessage;

    [Space]
    [SerializeField] private RectTransform[] rectsScale;
    [SerializeField] private ContinuousRotation[] continuousRotations;
    [SerializeField] private Image imageBack;
    [SerializeField] private Color backColor;

    [Space]
    [SerializeField] private float durationWindow = 1f;
    [SerializeField] private float durationText = 1f;

    public event Action OnClose;
    private float endH = -1f;

    public void OpenWindow (string message)
    {
        StopAllCoroutines();
        if (endH < 0f)
        {
            RectTransform rectTr = imageRect.GetComponent<RectTransform>();
            endH = rectTr.sizeDelta.y;
        }

        foreach (var rotation in continuousRotations)
        {
            rotation.StartRotation();
        }

        gameObject.SetActive(true);
        StartCoroutine(OpenTextWindow(message));

        foreach (var rect in rectsScale)
        {
            rect.DOKill(true);
            rect.transform.localScale = Vector3.zero;
            rect.DOScale(1f, 1f);
        }

        imageBack.color = Color.clear;
        imageBack.DOColor(backColor, 1f);
    }

    private IEnumerator OpenTextWindow(string message)
    {
        SoundManager.PlayInterfaceSFX("OpenPrediction");

        RectTransform rectTr = imageRect.GetComponent<RectTransform>();

        textMessage.text = "";
        rectTr.sizeDelta = new Vector2(rectTr.sizeDelta.x, 0f);
        rectTr.DOKill(true);

        yield return rectTr.DOSizeDelta(new Vector2(rectTr.sizeDelta.x, endH), durationWindow).WaitForCompletion();

        yield return new WaitForSeconds(0.5f);

        yield return StartCoroutine(WriteText(message));
    }

    private IEnumerator WriteText(string message, float speedKof = 1f)
    {
        // Устанавливаем полный текст, чтобы TextMeshPro мог распарсить теги
        textMessage.text = message;
        textMessage.ForceMeshUpdate(); // важно чтобы textInfo был актуален

        int totalChars = textMessage.textInfo.characterCount;
        textMessage.maxVisibleCharacters = 0; // скрываем всё

        int visible = 0;
        float timeType = Time.time - 0.15f;
        Tween tween = DOTween.To(() => visible,
                                 v => {
                                     visible = v;
                                     textMessage.maxVisibleCharacters = visible;

                                     if (Time.time - timeType > 0.15f)
                                     {
                                         timeType = Time.time;
                                         SoundManager.PlayInterfaceSFX("Type");
                                     }
                                 },
                                 totalChars,
                                 durationText / 100f * totalChars / speedKof)
                         .SetEase(Ease.Linear);

        yield return tween.WaitForCompletion();
    }

    private IEnumerator ClearText(float speedKof = 1f)
    {
        textMessage.ForceMeshUpdate(); // важно чтобы textInfo был актуален

        int totalChars = textMessage.textInfo.characterCount;
        textMessage.maxVisibleCharacters = 0; // скрываем всё

        int visible = 0;
        Tween tween = DOTween.To(() => totalChars,
                                 v => {
                                     visible = v;
                                     textMessage.maxVisibleCharacters = visible;
                                 },
                                 0,
                                 durationText / 100f * totalChars / speedKof)
                         .SetEase(Ease.Linear);
        yield return tween.WaitForCompletion();
    }

    public void Close()
    {
        StartCoroutine(CloseProcess());
    }

    private IEnumerator CloseProcess()
    {
        SoundManager.PlayInterfaceSFX("ClosePrediction");

        foreach (var rect in rectsScale)
        {
            rect.transform.localScale = Vector3.zero;
            rect.DOScale(0f, 1f);
        }

        RectTransform rectTr = imageRect.GetComponent<RectTransform>();
        StartCoroutine(ClearText(5f));
        imageBack.DOColor(Color.clear, durationWindow / 2.5f);
        yield return rectTr.DOSizeDelta(new Vector2(rectTr.sizeDelta.x, 0f), durationWindow / 2f).WaitForCompletion();

        OnClose?.Invoke();
        gameObject.SetActive(false);
    }
}
