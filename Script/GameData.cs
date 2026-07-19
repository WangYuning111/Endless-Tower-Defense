using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameData 
{
    public static int levelId;//关卡ID
    public static float coins;//金币数量

    public static int enemyCount;//剩余怪的数量
    public static int allEnemyCount;//所有怪物的數量
    public static int killCount;//已击杀的怪物数量

    public static float time;//游戏已经开始的时间
    public static float homeHP;//水晶血量 

    //根据关卡初始化数据
    public static void SetLevelData(int level)
    {
        levelId = level;
        coins = 1000 * level;
        enemyCount = 10000 * level;
        allEnemyCount = enemyCount;
        killCount = 0;
        time = 0;
        homeHP = 2000 * level;
    }
}
