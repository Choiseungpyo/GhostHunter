using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NormalGhost : GhostBase
{
    private float moveSpeed;
    private bool moving;

    public override void Initialize(GhostManager ghostManager, int index, GhostData ghostData = null, GhostSpawnPoint ghostSpawnPoint = null)
    {
        base.Initialize(ghostManager, index, ghostData, ghostSpawnPoint);
        moveSpeed = GetSpawnMoveSpeed();
        moving = true;
    }

    private void Update()
    {
        MoveGhost();
    }

    public override void MoveGhost()
    {
        if (!moving)
        {
            return;
        }

        moveSpeed = GetSpawnMoveSpeed();
        transform.position += new Vector3(moveSpeed, 0, 0);
        CheckOutOfBounds();
    }

    public override void ResetGhost()
    {
        if (manager == null)
        {
            manager = GhostManager.instance;
        }

        ResetAfterHit();
    }

    public override void OnHit(Collider2D hitCollider)
    {
        if (SceneManager.GetActiveScene().name == "Title")
        {
            ProcessTitleHit();
            return;
        }

        base.OnHit(hitCollider);
    }

    private void CheckOutOfBounds()
    {
        if (!IsOutOfSpawnBounds())
        {
            return;
        }

        moving = false;

        if (SceneManager.GetActiveScene().name == "Title")
        {
            ApplySpawnPoint();
            moving = true;
            return;
        }

        if (ResetAfterHit())
        {
            StartCoroutine(ActivateMoving());
        }
    }

    private bool ResetAfterHit()
    {
        if (SceneManager.GetActiveScene().name == "Main" && TimeController.instance.limitTime <= 50)
        {
            if (GhostSpawner.Current != null)
            {
                GhostSpawner.Current.RespawnMainGhost(this);
            }
            return false;
        }

        moveSpeed = GetSpawnMoveSpeed();
        ApplySpawnPoint();
        return true;
    }

    private IEnumerator ActivateMoving()
    {
        yield return new WaitForSeconds(Random.Range(1, 5));
        moving = true;
    }

    private void ProcessTitleHit()
    {
        SoundManager.instance.PlaySfx(SfxType.Attack);

        if (ghostIndex == 0)
        {
            Invoke(nameof(LoadStartGame), 0.5f);
        }
        else if (ghostIndex == 1)
        {
            Invoke(nameof(LoadTutorial), 0.5f);
        }
        else if (ghostIndex == 2)
        {
            Invoke(nameof(LoadQuitGame), 0.5f);
        }
    }

    private void LoadQuitGame()
    {
        Application.Quit();
    }

    private void LoadTutorial()
    {
        SceneManager.LoadScene("Tutorial");
    }

    private void LoadStartGame()
    {
        SceneManager.LoadScene("Main");
    }
}
