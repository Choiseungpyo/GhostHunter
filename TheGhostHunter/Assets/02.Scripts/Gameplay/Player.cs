using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;


public class Player : Singleton<Player>
{
    private const string FullHpSpritePath = "Player/FullHp";
    private const string WornUpHpSpritePath = "Player/WornUpHP";
    private const string GhostEventChannelResourcesPath = "So/GhostEventChannel";

    [FormerlySerializedAs("killedGhostCnt"), SerializeField] private Text killedGhostCountText;
    [SerializeField] private GhostEventChannel ghostEventChannel;

    [HideInInspector]
    public int hp = 3;



    [FormerlySerializedAs("HpImg"), SerializeField] private GameObject[] hpImages = new GameObject[3];

    private Image[] hpImageComponents;
    private Sprite fullHpSprite;
    private Sprite wornUpHpSprite;
    private int lastHp = -1;
    private int lastKilledGhostCnt = -1;


    protected override void Awake()
    {
        base.Awake();
        CacheHpImages();
        fullHpSprite = Resources.Load<Sprite>(FullHpSpritePath);
        wornUpHpSprite = Resources.Load<Sprite>(WornUpHpSpritePath);

        for(int i=0; i<hpImages.Length; i++)
        {
            hpImages[i].SetActive(true);
        }

        LoadHpData();
    }

    private void OnEnable()
    {
        LoadGhostEventChannel();
        if (ghostEventChannel != null)
        {
            ghostEventChannel.GhostWrongHit += HandleGhostWrongHit;
        }
    }

    private void OnDisable()
    {
        if (ghostEventChannel != null)
        {
            ghostEventChannel.GhostWrongHit -= HandleGhostWrongHit;
        }
    }


    private void Update()
    {
        SetPlayerHpUI();
        SetKilledGhostCnt();
    }

    private void SetPlayerHpUI()
    {
        if (hp == lastHp)
        {
            return;
        }

        lastHp = hp;
        for(int i=0; i<3; i++)
        {
            if(hp == 3) //hp 3
            {
                hpImageComponents[i].sprite = fullHpSprite;
            }
            else if(hp == 2) //hp 2
            {
                hpImageComponents[i].sprite = fullHpSprite;
                if (i == 2)
                {
                    hpImageComponents[i].sprite = wornUpHpSprite;
                    break;
                }              
            }
            else if(hp == 1)
            {
                hpImageComponents[i].sprite = fullHpSprite;
                if (i == 1 || i ==2)
                {
                    hpImageComponents[i].sprite = wornUpHpSprite;
                }              
            }
            else
            {
                hpImageComponents[i].sprite = wornUpHpSprite;
            }
        }
    }

    private void SetKilledGhostCnt()
    {
        if (GhostManager.instance == null || killedGhostCountText == null)
        {
            return;
        }

        int killedGhostCnt = GhostManager.instance.TotalKilledGhostCnt;
        if (killedGhostCnt == lastKilledGhostCnt)
        {
            return;
        }

        lastKilledGhostCnt = killedGhostCnt;
        killedGhostCountText.text = killedGhostCnt.ToString();
    }

    private void CacheHpImages()
    {
        hpImageComponents = new Image[hpImages.Length];
        for (int i = 0; i < hpImages.Length; i++)
        {
            if (hpImages[i] != null)
            {
                hpImageComponents[i] = hpImages[i].GetComponent<Image>();
            }
        }
    }

    public void SaveHpData()
    {
        SaveManager.instance.SaveHp(hp);
    }

    private void LoadHpData()
    {
        hp = SaveManager.instance.LoadHp(3);
    }

    private void HandleGhostWrongHit(GhostBase ghost, GhostData data)
    {
        hp -= 1;
    }

    private void LoadGhostEventChannel()
    {
        if (ghostEventChannel == null)
        {
            ghostEventChannel = Resources.Load<GhostEventChannel>(GhostEventChannelResourcesPath);
        }
    }

   
}//End Class
