using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] tetrominoes;

    private Board board;

    private void Start()
    {
        board = FindAnyObjectByType<Board>();

        SpawnNext();
    }

    public void SpawnNext()
    {
        int index = Random.Range(0, tetrominoes.Length);
        GameObject tetromino = Instantiate(tetrominoes[index], transform.position, Quaternion.identity);

        if (!board.IsValidPosition(tetromino.transform))
        {
            Destroy(tetromino);
        }
    }
}