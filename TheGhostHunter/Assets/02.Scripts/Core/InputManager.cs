using UnityEngine;

public class InputManager : MonoBehaviour
{
    private void Update()
    {
        DetectInput();
    }

    private void DetectInput()
    {
        if (Camera.main == null)
        {
            return;
        }

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                RaycastTarget(touch.position);
            }

            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            RaycastTarget(Input.mousePosition);
        }
    }

    private void RaycastTarget(Vector2 screenPosition)
    {
        Vector2 pos = Camera.main.ScreenToWorldPoint(screenPosition);
        RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);

        if (hit.collider == null)
        {
            return;
        }

        GhostBase ghost = hit.collider.GetComponent<GhostBase>();
        if (ghost == null)
        {
            return;
        }

        ghost.OnHit(hit.collider);
    }
}
