using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int digsRemaining = 25;
    public int health = 100;
    public int maxHP = 100;

    public int souvenirsCollected = 0;
    public int totalSouvenirs = 3;

    void Awake()
    {
        Instance = this;
    }

    public void RevealContent(TileContent content)
    {
        switch (content)
        {
            case TileContent.SunCoin:
                digsRemaining += 5;
                Debug.Log("Sun Coin found! +5 digs!");
                break;

            case TileContent.FireCoin:
                Debug.Log("Fire Coin found! Destroying nearby environment!");
                PlayerController.Instance.ActivateFire();
                break;

            case TileContent.WaterCoin:
                health = maxHP;
                Debug.Log("Water Coin found! Health is restored!");

                if(souvenirsCollected >= totalSouvenirs)
                {
                    Debug.Log("All coins have been found!");
                }
                break;
        }
    }
}
