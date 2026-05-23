using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class LotteryChecker
{
    public static int CalculateRank(HashSet<int> ticket, HashSet<int> winning, HashSet<int> bonus)
    {
        // データが空でないかチェック
        if (ticket == null || winning == null || bonus == null) return 0;

        // Intersectで共通する数字を取り出して数える
        int hitCount = ticket.Intersect(winning).Count();
        int bonusHitCount = ticket.Intersect(bonus).Count();

        if (hitCount == 7) return 1;
        if (hitCount == 6 && bonusHitCount >= 1) return 2;
        if (hitCount == 6) return 3;
        if (hitCount == 5) return 4;
        if (hitCount == 4) return 5;
        if (hitCount == 3 && bonusHitCount >= 1) return 6;

        return 0;
    }
}