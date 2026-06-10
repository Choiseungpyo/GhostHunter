using UnityEngine;
using UnityEngine.UI;

public class PurpleGhostWaitState : IPurpleGhostState
{
    private const float StealDelay = 2f;

    public PurpleGhost.PurpleGhostState State => PurpleGhost.PurpleGhostState.Wait;
    private float elapsedTime;

    public void Enter(PurpleGhost ghost)
    {
        elapsedTime = 0f;
    }

    public void Update(PurpleGhost ghost)
    {
        elapsedTime += UnityEngine.Time.deltaTime;
        if (elapsedTime < StealDelay)
        {
            return;
        }

        StealItem(ghost);
        ghost.ChangeState(new PurpleGhostGoState());
    }

    public void Exit(PurpleGhost ghost)
    {
    }

    private void StealItem(PurpleGhost ghost)
    {
        int targetIndex = ghost.PurpleGhostPosIndex;

        if (Item.instance.usingItemIGP && targetIndex != 0)
        {
            Item.instance.usingItemIGP = false;
            GameObject.Find("ItemBtn" + targetIndex).GetComponent<Image>().color = Color.white;
        }
        else if (Item.instance.usingItemRGS && targetIndex != 0)
        {
            Item.instance.usingItemRGS = false;
            GameObject.Find("ItemBtn" + targetIndex).GetComponent<Image>().color = Color.white;
        }

        ghost.SetStolenItemSprite(Item.instance.playerItem[targetIndex]);
        Item.instance.ItemImg[targetIndex].sprite = Resources.Load<Sprite>(PurpleGhost.EmptyItemResourcePath);
        Item.instance.playerItem[targetIndex] = PurpleGhost.EmptyItemName;
    }
}
