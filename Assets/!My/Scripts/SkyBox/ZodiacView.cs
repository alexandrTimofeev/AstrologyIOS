using DG.Tweening;
using System;
using UnityEngine;

public enum ZodiacSign { None, Aries, Taurus, Gemini, Cancer, Leo, Virgo, Libra, Scorpio, Sagittarius, Capricorn, Aquarius, Pisces }

public class ZodiacView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private ZodiacSign sign;

    [Space]
    [SerializeField] private Color colorNormal = new Color(0.8f, 0.8f, 0.8f, 0.2f);
    [SerializeField] private Color colorView = Color.yellow;
    [SerializeField] private float colorDuration = 1f;

    private bool isView = false;

    public ZodiacSign Sign => sign;

    public void View(bool view)
    {
        if (isView == view)
            return;

        isView = view;


        if (view)
        {
            Color startColor = spriteRenderer.color;
            Color middleColor = new Color(colorView.r, colorView.g, colorView.b, 1f);
            Color endColor = colorView;

            SoundManager.PlayInterfaceSFX("BlinkStars");
            spriteRenderer.DOColor(middleColor, colorDuration / 2f)
                    .OnComplete(() =>
                    {
                        spriteRenderer.DOColor(endColor, colorDuration / 2f);
                    });
        }
        else
        {
            spriteRenderer.DOColor(colorNormal, colorDuration / 2f);
        }
    }
}
