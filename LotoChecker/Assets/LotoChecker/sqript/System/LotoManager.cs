using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LotoManager : MonoBehaviour
{
    public List<ButtonGroup> groups;    // 各ボタンチームを管理するための List型変数 groups を宣言
    public RankView rankView;
    public RestartButton restartButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void CheckResults()
    {
        // 当選番号とボーナス番号の変数宣言
        HashSet<int> winningNumbers = new HashSet<int>();
        HashSet<int> bonusNumbers = new HashSet<int>();

        foreach (var group in groups)
        {
            if (group.groupType == ButtonGroup.GroupType.Winning)
            {
                winningNumbers = group.GetValues();
                Debug.Log(string.Join(" ", winningNumbers));
            }
            else if (group.groupType == ButtonGroup.GroupType.Bonus)
            {
                bonusNumbers = group.GetValues();
                Debug.Log(string.Join(" ", bonusNumbers));
            }
        }

        // 当選番号とボーナス番号が選ばれていなかった時の安全対策
        if (winningNumbers.Count == 0)
        {
            Debug.LogWarning("当選番号が設定されていません");
            return;
        }

        if (bonusNumbers.Count == 0)
        {
            Debug.LogWarning("ボーナス番号が設定されていません");
            return;
        }


        Debug.Log("チェック開始!");

        foreach (var group in groups)
        {
            if (group.groupType == ButtonGroup.GroupType.Ticket)
            {
                HashSet<int> ticketNumbers = group.GetValues();

                // LotteryCheckerを呼び出す
                int rank = LotteryChecker.CalculateRank(ticketNumbers, winningNumbers, bonusNumbers);

                if (group.rankView != null)
                {
                    group.rankView.ShowRank(rank);
                }

                // var selectedValues = group.GetValues();
                // List<int> orderedValues = selectedValues.OrderBy(x => x).ToList();
                Debug.Log($"{group.gameObject.name} は {rank} 等でした！");

                // リアルタイム更新に変更したので削除
                // group.ShowResult();
            }
        }
        restartButton.EnableButton();
    }

    // オールクイックボタンを押したときの処理
    public void AllQuickPick()
    {
        foreach (var group in groups)
        {
            // 対象 GroupType [ticket]
            if (group.groupType == ButtonGroup.GroupType.Ticket)
            {
                group.QuickPick();
            }
        }
        Debug.Log("全てのチケットを選択しました");
    }

    // オールリセットボタンを押したときの処理
    public void AllReset()
    {
        foreach (var group in groups)
        {
            // 対象 GroupType [ticket]
            if (group.groupType == ButtonGroup.GroupType.Ticket)
            {
                group.ResetSelection();
            }
        }
    }

    // リスタートボタンが押されたときの処理
    public void RestartApp()
    {
        // チケットの選択解除
        // AllReset();

        // 結果表示を消す
        foreach (var group in groups)
        {
            if (group.groupType == ButtonGroup.GroupType.Ticket && group.rankView != null)
            {
                group.rankView.ClearResult();
            }
        }
    }

    // セーブ用メソッド
    public string GetTicketDataForSave()
    {
        foreach (var group in groups)
        {
            if (group.groupType == ButtonGroup.GroupType.Ticket)
            {
                HashSet<int> numbers = group.GetValues();
                return string.Join(",", numbers);
            }
        }
        return "";
    }

    // ロード用メソッド
    public void LoadTicketDataFromSave(string savedData)
    {
        if (string.IsNullOrEmpty(savedData)) return;

        string[] strNumbers = savedData.Split(',');
        List<int> numbersToSelect = new List<int>();

        // int型　のリストを作成
        foreach (string str in strNumbers)
        {
            if (int.TryParse(str, out int num))
            {
                numbersToSelect.Add(num);
            }
        }

        AllReset();

        // 復元した数字をチケットに適用する
        foreach (var group in groups)
        {
            if (group.groupType == ButtonGroup.GroupType.Ticket)
            {
                group.ApplySavedNumbers(numbersToSelect);
            }
        }
        Debug.Log("復元しました");
    }
}
