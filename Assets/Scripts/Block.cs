using UnityEditor.Build.Content;
using UnityEngine;

public enum TileContent
{
    Empty,
    SunCoin,
    FireCoin,
    WaterCoin,
    Souvenir
}

public class Block : MonoBehaviour
{
    public bool isBroken = false;
    public TileContent content;

    public void BreakBlock()
    {
        if (isBroken) return;

        isBroken = true;

        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        GameManager.Instance.RevealContent(content);
    }
}
