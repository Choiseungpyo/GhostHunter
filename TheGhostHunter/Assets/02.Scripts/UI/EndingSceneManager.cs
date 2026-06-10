using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class EndingSceneManager : MonoBehaviour
{
    [FormerlySerializedAs("totalKilledGhostTxt"), SerializeField] private Text totalKilledGhostText;
    [FormerlySerializedAs("reasonWhyGameEndedTxt"), SerializeField] private Text reasonWhyGameEndedText;
    [FormerlySerializedAs("killedGhostCntTxt"), SerializeField] private Text[] killedGhostCountTexts = new Text[9]; //하얀색기본, 빨간색기본, 파란색기본,하얀색부우부우, 빨간색부우부우, 파란색부우부우, 보라색, 검정색네온, 노란색 

    private int totalKilledGhostCnt;
    private readonly int[] killedGhostCnt = new int[9];
    private string reasonWhyGameEnded;

    private void Start()
    {
        LoadEndingData();
        ViewKilledGhostCnt();
        if (reasonWhyGameEndedText != null)
        {
            reasonWhyGameEndedText.text = "끝난 이유 :" + reasonWhyGameEnded + System.Environment.NewLine + "(나중에 없앨 텍스트임)";
        }
    }

    //Replay Button 클릭 시
    public void Replay()
    {
        //사운드
        SoundManager.instance.PlaySfx(SfxType.Click);

        Invoke("LoadStartGame", 0.5f);
    }

    //Title Button 클릭 시
    public void GoTitle()
    {
        //사운드
        SoundManager.instance.PlaySfx(SfxType.Click);

        Invoke("LoadTitle", 0.5f);
    }

    private void ViewKilledGhostCnt()
    {
        if (totalKilledGhostText != null)
        {
            totalKilledGhostText.text = "Killed Ghost : " + totalKilledGhostCnt.ToString();
        }

        for(int i=0; i < killedGhostCnt.Length && i < killedGhostCountTexts.Length; i++)
        {
            if (killedGhostCountTexts[i] != null)
            {
                killedGhostCountTexts[i].text = ": " + killedGhostCnt[i].ToString();
            }
        }
    }

    private void LoadEndingData()
    {
        reasonWhyGameEnded = SaveManager.instance.LoadReasonWhyGameEnded("");
        SaveManager.instance.LoadKilledGhostCounts(out totalKilledGhostCnt, killedGhostCnt);
    }

    private void LoadTitle()
    {
        SceneManager.LoadScene("Title");
    }

    private void LoadStartGame()
    {
        SceneManager.LoadScene("Main");
    }

}//End Class
