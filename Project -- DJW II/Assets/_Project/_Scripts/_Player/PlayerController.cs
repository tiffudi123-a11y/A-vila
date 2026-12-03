using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    Camera cam;

    void Start() => cam = Camera.main;

    void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 mouse = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 dir = mouse - (Vector2)transform.position;

            if (dir.sqrMagnitude > 0.01f)
            {
                transform.up = dir; // aponta para o mouse (sprite desenhado para cima)
                transform.position = Vector2.MoveTowards(transform.position, mouse, moveSpeed * Time.deltaTime);
            }
        }
    }
}
