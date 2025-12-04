
using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;

public class MyDataWindow : WindowUI
{
    [SerializeField] private TMP_Dropdown dropdownDay;
    [SerializeField] private TMP_Dropdown dropdownMounth;

    public event Action OnChangeDate;
    public event Action<int> OnSetDateDay;
    public event Action<int> OnSetDateMounth;

    public override void Open()
    {
        base.Open();

        UpdateUI();
    }

    private void UpdateUI()
    {
        dropdownDay.ClearOptions();
        for (int i = 0; i < 31 ; i++)
            dropdownDay.options.Add(new TMP_Dropdown.OptionData((i + 1).ToString()));

        dropdownMounth.ClearOptions();
        for (int i = 0; i < 12; i++)
            dropdownMounth.options.Add(new TMP_Dropdown.OptionData((i + 1).ToString()));

        dropdownDay.value = ZodiacPredictionProvider.GetPlayerDays() - 1;
        dropdownMounth.value = ZodiacPredictionProvider.GetPlayerMonth() - 1;
    }

    public void SetDaysDropbox(int value)
    {
        OnSetDateDay?.Invoke(value + 1);
        OnChangeDate?.Invoke();
    }

    public void SetMounthDropbox(int value)
    {
        OnSetDateMounth?.Invoke(value + 1);
        OnChangeDate?.Invoke();
    }
}
