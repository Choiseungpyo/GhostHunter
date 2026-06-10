using UnityEngine;

public class PurpleGhost : GhostBase
{
    public const string EmptyItemName = "empty";
    public const string EmptyItemResourcePath = "Item/empty";
    private const string ItemResourcePath = "Item/";
    private const string GhostEventChannelResourcesPath = "So/GhostEventChannel";
    private static readonly Vector2 HiddenPosition = new Vector2(4f, 0f);
    public static readonly Vector2 ExitPosition = new Vector2(-4f, 0f);
    public static readonly Vector2 FirstItemPosition = new Vector2(2.33f, -4.05f);

    public enum PurpleGhostState
    {
        Come,
        Find,
        Wait,
        Go
    }

    public PurpleGhostState State => currentState != null ? currentState.State : PurpleGhostState.Come;
    public int PurpleGhostPosIndex { get; private set; }

    [SerializeField] private SpriteRenderer stolenItemRenderer;
    [SerializeField] private GhostEventChannel ghostEventChannel;
    private float movingDistance = 3.0f;
    private Vector2 destinationPos;
    private bool moveScheduled;
    private Vector2 currentPos = new Vector2(4, 0);
    private bool stateUpdateEnabled;
    private IPurpleGhostState currentState;

    public override void Initialize(GhostManager ghostManager, int index, GhostData ghostData = null, GhostSpawnPoint ghostSpawnPoint = null)
    {
        base.Initialize(ghostManager, index, ghostData, ghostSpawnPoint);
        LoadGhostEventChannel();
        Configure();
        ghostEventChannel?.RaisePurpleGhostReady(this);
    }

    public void Configure()
    {
        MoveTo(HiddenPosition);
        destinationPos = FirstItemPosition;
        moveScheduled = false;
        stateUpdateEnabled = false;
        ChangeState(new PurpleGhostComeState());
        SetStolenItemSprite(EmptyItemName);
    }

    public void ScheduleFirstAppearance(float delay)
    {
        Invoke(nameof(FirstAppearance), delay);
    }

    private void Update()
    {
        if (!stateUpdateEnabled)
        {
            return;
        }

        currentState?.Update(this);
    }

    public override void ResetGhost()
    {
        CancelInvoke(nameof(FirstAppearance));
        transform.SetSiblingIndex(0);
        MoveTo(HiddenPosition);
        destinationPos = FirstItemPosition;
        moveScheduled = false;
        stateUpdateEnabled = false;
        SetStolenItemSprite(EmptyItemName);
        ChangeState(new PurpleGhostComeState());
        ScheduleAppearance(GetRandomTimeToAppear());
    }

    public Vector2 ChooseRandomItemPosition()
    {
        float[] positions = new float[6];
        positions[5] = -1.05f;
        positions[4] = -0.37f;
        positions[3] = 0.3f;
        positions[2] = 0.98f;
        positions[1] = 1.65f;
        positions[0] = 2.33f;

        int randomIndex = Random.Range(0, 6);
        while (Item.instance.playerItem[randomIndex] == EmptyItemName)
        {
            randomIndex = Random.Range(0, 6);
        }

        PurpleGhostPosIndex = randomIndex;
        return new Vector2(positions[randomIndex], -4.05f);
    }

    private void FirstAppearance()
    {
        moveScheduled = false;
        stateUpdateEnabled = true;
        ChangeState(new PurpleGhostComeState());
    }

    public bool HasItemToSteal()
    {
        return !AllItemsAreEmpty();
    }

    private bool AllItemsAreEmpty()
    {
        for (int i = 0; i < Item.instance.playerItem.Length; i++)
        {
            if (Item.instance.playerItem[i] != EmptyItemName)
            {
                return false;
            }
        }

        //Debug.Log("아이템이 전부 비어있습니다");
        return true;
    }

    public void SetStolenItemSprite(string itemName)
    {
        if (stolenItemRenderer != null)
        {
            stolenItemRenderer.sprite = Resources.Load<Sprite>(ItemResourcePath + itemName);
        }
    }

    private int GetRandomTimeToAppear()
    {
        return Random.Range(8, 13);
    }

    public void ScheduleNextAppearance()
    {
        ScheduleAppearance(GetRandomTimeToAppear());
    }

    private void ScheduleAppearance(float delay)
    {
        if (moveScheduled)
        {
            return;
        }

        stateUpdateEnabled = false;
        moveScheduled = true;
        Invoke(nameof(FirstAppearance), delay);
    }

    public void HideAtRight()
    {
        stateUpdateEnabled = false;
        MoveTo(HiddenPosition);
        destinationPos = FirstItemPosition;
    }

    public void ChangeState(IPurpleGhostState nextState)
    {
        currentState?.Exit(this);
        currentState = nextState;
        currentState?.Enter(this);
    }

    public void SetDestination(Vector2 destination)
    {
        destinationPos = destination;
    }

    public bool MoveToDestination()
    {
        Vector2 direction = destinationPos - currentPos;
        if (direction == Vector2.zero)
        {
            return true;
        }

        direction.Normalize();

        Vector2 nextPos = currentPos + direction * (Time.deltaTime * ApplyItemSpeedModifier(movingDistance));
        float nextDistance = Vector2.Distance(nextPos, currentPos);
        float destinationDistance = Vector2.Distance(destinationPos, currentPos);

        if (nextDistance >= destinationDistance)
        {
            MoveTo(destinationPos);
            return true;
        }

        MoveTo(nextPos);
        return false;
    }

    public void RaiseFindStarted()
    {
        LoadGhostEventChannel();
        ghostEventChannel?.RaisePurpleGhostFindStarted(this);
    }

    private void MoveTo(Vector2 position)
    {
        currentPos = position;
        transform.position = new Vector3(position.x, position.y, 0);
    }

    public bool CanCloseItemCompartment()
    {
        return transform.position.x >= 3.25f || transform.position.y > -4.05f;
    }

    public bool IsOutsideShopBlockArea()
    {
        return transform.position.x >= 3.25f || transform.position.x <= -3.25f;
    }

    private void LoadGhostEventChannel()
    {
        if (ghostEventChannel == null)
        {
            ghostEventChannel = Resources.Load<GhostEventChannel>(GhostEventChannelResourcesPath);
        }
    }
}
