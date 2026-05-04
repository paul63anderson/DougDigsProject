using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int width = 15;
    public int height = 15;
    public GameObject blockPrefab;

    public Block[,] grid;

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        grid = new Block[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject obj = Instantiate(blockPrefab, new Vector2(x, y), Quaternion.identity);
                obj.transform.localScale = Vector3.one;
                //float spacing = 1.2f;
                //GameObject obj = Instantiate(blockPrefab, new Vector2(x * spacing, y * spacing), Quaternion.identity);
                Block block = obj.GetComponent<Block>();

                block.content = GetRandomContent();

                grid[x, y] = block;
            }
        }
    }

    TileContent GetRandomContent()
    {
        int roll = Random.Range(0, 100);

        if (roll < 5) return TileContent.SunCoin;
        if (roll < 10) return TileContent.FireCoin;
        if (roll < 13) return TileContent.WaterCoin;

        return TileContent.Empty;
    }

    public Block GetBlock(Vector2 pos)
    {
        int x = Mathf.RoundToInt(pos.x);
        int y = Mathf.RoundToInt(pos.y);

        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return grid[x, y];
        }

        return null;
    }
}
