using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimeController : Singleton<TimeController>
{
    [SerializeField] private Text TimeText;
    [HideInInspector] public float limitTime = 60;

    private int lastDisplayTime = int.MinValue;

    protected override void Awake()
    {
        base.Awake();

        LoadTimeData();
    }

    private void Update()
    {
        limitTime -= Time.deltaTime;
        UpdateTimeText();
    }

    private void UpdateTimeText()
    {
        if (TimeText == null)
        {
            return;
        }

        int displayTime = Mathf.RoundToInt(limitTime);
        if (displayTime == lastDisplayTime)
        {
            return;
        }

        lastDisplayTime = displayTime;
        TimeText.text = displayTime.ToString();
    }

    public void SaveTimeData()
    {
        SaveManager.instance.SaveLimitTime(limitTime);
    }

    private void LoadTimeData()
    {
        limitTime = SaveManager.instance.LoadLimitTime(60);
    }
}
