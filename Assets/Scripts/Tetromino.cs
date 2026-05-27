using UnityEngine;

public class Tetromino : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 3f;
    [SerializeField] private float softDropSpeed = 15;
    [SerializeField] private bool canRotate;

    private float fallTimer;

    private Board board;

    private void Start()
    {
        board = FindAnyObjectByType<Board>();

        if (!board.IsValidPosition(transform))
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        HandleInput();
        Fall();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            Move(Vector3.left);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            Move(Vector3.right);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (canRotate)
            {
                Rotate();
            }
        }
    }

    private void Fall()
    {
        float currentFallSpeed;

        if (Input.GetKey(KeyCode.DownArrow))
        {
            currentFallSpeed = 1 / softDropSpeed;
        }
        else
        {
            currentFallSpeed = 1 / fallSpeed;
        }

        fallTimer += Time.deltaTime;

        if (fallTimer >= currentFallSpeed)
        {
            Move(Vector3.down);
            fallTimer = 0;
        }
    }

    private void Move(Vector3 direction)
    {
        transform.position += direction;

        if (board.IsValidPosition(transform))
        {
            return;
        }

        transform.position -= direction;

        if (direction == Vector3.down)
        {
            board.AddToGrid(transform);
            board.ClearLines();

            FindAnyObjectByType<Spawner>().SpawnNext();
            enabled = false;
        }
    }

    private void Rotate()
    {
        transform.Rotate(0, 0, -90);

        foreach (Transform block in transform)
        {
            block.Rotate(0, 0, 90);
        }

        if (!board.IsValidPosition(transform))
        {
            transform.Rotate(0, 0, 90);

            foreach (Transform block in transform)
            {
                block.Rotate(0, 0, -90);
            }
        }
    }
}