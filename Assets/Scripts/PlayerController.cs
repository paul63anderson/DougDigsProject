using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    public GridManager gridManager;

    private Vector2 position;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        position = transform.position;
    }

    void Update()
    {
        HandleMovement();
        HandleDig();
    }

    void HandleMovement()
    {
        if (Input.GetKeyDown(KeyCode.W)) Move(Vector2.up);
        if (Input.GetKeyDown(KeyCode.S)) Move(Vector2.down);
        if (Input.GetKeyDown(KeyCode.A)) Move(Vector2.left);
        if (Input.GetKeyDown(KeyCode.D)) Move(Vector2.right);
    }

    void Move(Vector2 dir)
    {
        Vector2 newPos = position + dir;

        Block block = gridManager.GetBlock(newPos);

        if (block == null || block.isBroken)
        {
            position = newPos;
            transform.position = position;
        }
    }

    void HandleDig()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (GameManager.Instance.digsRemaining <= 0)
            {
                Debug.Log("No more energy left! You lose!");
                return;
            }

            Vector2 target = position + Vector2.up;

            Block block = gridManager.GetBlock(target);

            if (block != null && !block.isBroken)
            {
                block.BreakBlock();
                GameManager.Instance.digsRemaining--;
            }
        }
    }

    public void ActivateFire()
    {
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector2 pos = position + new Vector2(x, y);
                Block block = gridManager.GetBlock(pos);

                if (block != null)
                {
                    block.BreakBlock();
                }
            }
        }
    }
}
