using System.Collections;
using UnityEngine;

public class BlackNeonGhost : GhostBase
{
    private readonly Vector3 hiddenPosition = new Vector3(0, 6, 0);
    private readonly Vector3[] positions =
    {
        new Vector3(-2.1f, 0.35f, 0),
        new Vector3(1.8f, -0.85f, 0),
        new Vector3(-2, -2.8f, 0)
    };
    private readonly Vector3[] scales =
    {
        new Vector3(0.2f, 0.2f, 1),
        new Vector3(0.25f, 0.25f, 1),
        new Vector3(0.3f, 0.3f, 1)
    };

    private bool moving = true;

    public override void Initialize(GhostManager ghostManager, int index, GhostData ghostData = null, GhostSpawnPoint ghostSpawnPoint = null)
    {
        base.Initialize(ghostManager, index, ghostData, ghostSpawnPoint);
        moving = true;
        transform.position = hiddenPosition;
    }

    public void ScheduleFirstAppearance(float delay)
    {
        Invoke(nameof(AllowAppearance), delay);
    }

    private void Update()
    {
        MoveGhost();
    }

    public override void MoveGhost()
    {
        if (!moving)
        {
            StartCoroutine(ChangePosition());
        }
    }

    public override void ResetGhost()
    {
        StopAllCoroutines();
        CancelInvoke(nameof(AllowAppearance));
        moving = true;
        transform.position = hiddenPosition;
        Invoke(nameof(AllowAppearance), GetRandomTimeToAppear());
    }

    private IEnumerator ChangePosition()
    {
        moving = true;
        int index = Random.Range(0, positions.Length);
        transform.localScale = scales[index];
        transform.position = positions[index];

        yield return new WaitForSeconds(0.7f);

        transform.position = hiddenPosition;
        Invoke(nameof(AllowAppearance), GetRandomTimeToAppear());
    }

    private void AllowAppearance()
    {
        moving = false;
    }

    private int GetRandomTimeToAppear()
    {
        return Random.Range(5, 9);
    }
}
