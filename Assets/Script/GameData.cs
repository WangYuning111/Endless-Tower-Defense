using UnityEngine;

public class GameData 
{
    public static int levelId;
    public static float coins;

    public static int enemyCount;
    public static int allEnemyCount;
    public static int killCount;

    public static float time;
    public static float homeHP;
    public static float maxHomeHP;
    
    public static bool EnterGameDirectly = false;
    
    public static float gameSpeed = 1f;

    public static void SetLevelData(int level)
    {
        levelId = level;
        coins = 500 + (level - 1) * 200;
        enemyCount = 30 + (level - 1) * 5;
        allEnemyCount = enemyCount;
        killCount = 0;
        time = 0;
        homeHP = 500;
        maxHomeHP = homeHP;
        gameSpeed = 1f;
        EnterGameDirectly = false;
    }
}
