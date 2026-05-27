using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField] private int width = 10;
    [SerializeField] private int height = 20;

    private Transform[,] grid;

    private void Awake()
    {
        grid = new Transform[width, height];
    }

    public bool IsValidPosition(Transform tetromino)
    {
        foreach (Transform block in tetromino)
        {
            Vector2Int pos = new Vector2Int(Mathf.RoundToInt(block.position.x), Mathf.RoundToInt(block.position.y));

            if (!InsideBorder(pos))
            {
                return false;
            }

            if (pos.y < height && grid[pos.x, pos.y] != null)
            {
                return false;
            }
        }

        return true;
    }

    private bool InsideBorder(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < width && pos.y >= 0;
    }

    public void AddToGrid(Transform tetromino)
    {
        foreach (Transform block in tetromino)
        {
            Vector2Int pos = new Vector2Int(Mathf.RoundToInt(block.position.x), Mathf.RoundToInt(block.position.y));

            if (pos.y < height)
            {
                grid[pos.x, pos.y] = block;
            }
        }
    }

    public void ClearLines()
    {
        for (int y = 0; y < height; y++)
        {
            if (HasLine(y))
            {
                DeleteLine(y);
                MoveDown(y + 1);
                y--;
            }
        }
    }

    private bool HasLine(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] == null)
            {
                return false;
            }
        }

        return true;
    }

    private void DeleteLine(int y)
    {
        for (int x = 0; x < width; x++)
        {
            Destroy(grid[x, y].gameObject);
            grid[x, y] = null;
        }
    }

    private void MoveDown(int startY)
    {
        for (int y = startY; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, y] != null)
                {
                    grid[x, y - 1] = grid[x, y];
                    grid[x, y] = null;
                    grid[x, y - 1].position += Vector3.down;
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = new Vector3(x, y, 0);
                Gizmos.DrawWireCube(pos, Vector3.one);
            }
        }
    }
}