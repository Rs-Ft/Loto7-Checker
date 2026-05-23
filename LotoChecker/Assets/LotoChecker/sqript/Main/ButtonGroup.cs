using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

public class ButtonGroup : MonoBehaviour
{
    public enum GroupType
    {
        Winning,
        Bonus,
        Ticket
    }

    private SelectableButton[] buttons;
    public ResultView resultView;
    public GroupType groupType;
    public RankView rankView;

    void Awake()
    {
        resultView = GetComponentInChildren<ResultView>();
        buttons = GetComponentsInChildren<SelectableButton>();
        if (rankView == null)
        {
            rankView = GetComponentInChildren<RankView>();
        }
    }

    // グループの種類に応じた最大選択数を返すメソッド
    public int GetMaxPickCount()
    {
        switch (groupType)
        {
            case GroupType.Winning: return 7;
            case GroupType.Bonus:   return 2;
            case GroupType.Ticket:  return 7;
            default: return 0;
        }
    }

    public HashSet<int> GetValues()
    {
        HashSet<int> values = new HashSet<int>();

        foreach (var b in buttons)
        {
            if (b.isSelected)
                values.Add(b.value);      
        }
        return values;
    }

    // 入力チェックを追加 -> まだ新しいボタンを選択できる状態かどうかを判定する
    // => GetMaxPickCount() に対応できる状態に変更
    public bool CanSelectMore()
    {
        return GetValues().Count < GetMaxPickCount();
        /*
        var currentCount = GetValues().Count;

        switch (groupType)
        {
            case GroupType.Winning: // 当選番号は7つまで
            case GroupType.Ticket:  // チケットも7つまで
                return currentCount < 7;

            case GroupType.Bonus:   // ボーナス番号は2つまで
                return currentCount < 2;

            default:
                return false;
        }
        */
    }

    // 選択結果の表示を依頼するメソッド　-> リアルタイム更新に変更
    public void ShowResult()
    {
        var values = GetValues();

        // resultView の string.Joinは0個のときに自動で空文字にしてくれるので削除
        // if (values.Count == 0) return;

        resultView.ShowValues(values);
    }

    // 選択を全てリセットするメソッド -> リアルタイム更新対応に変更
    public void ResetSelection()
    {
        foreach (var b in buttons)
        {
            b.SetState(false);
        }

        // リセットした結果を画面に反映（リアルタイム更新時に追加）
        ShowResult();
    }

    // ランダムに7つ選択するメソッド(クイックピック) -> リアあるタイム更新対応に変更
    // => HashSetとremoveAtの複合型に変更
    public void QuickPick()
    {
        ResetSelection();   // 全てリセットする

        // 7つ選ぶ処理（groupTypeがWinningの場合のみ動作させるなどの制御も可能）
        // if (groupType != GroupType.Winning) return;

        int pickCount = GetMaxPickCount();

        if (pickCount == 0) return;

        // ランダムに7つの異なるボタンを選ぶ
        List<SelectableButton> availableButtons = new List<SelectableButton>(buttons);
        HashSet<SelectableButton> pickedButtons = new HashSet<SelectableButton>();

        for (int i = 0; i < pickCount; i++)
        {
            if (availableButtons.Count == 0) break;

            // ランダムなインデックスを取得
            int randomIndex = Random.Range(0, availableButtons.Count);
            SelectableButton selected = availableButtons[randomIndex];

            // 選ばれたボタンの状態を ON にする
            //availableButtons[randomIndex].SetState(true);

            pickedButtons.Add(selected);

            // 同じボタンが再度選ばれないようにリストから削除
            availableButtons.RemoveAt(randomIndex);
        }

        foreach (var b in pickedButtons)
        {
            b.SetState(true);
        }

        // クイックピックした結果を画面に反映（リアルタイム更新時に追加）
        ShowResult();
    }

    public void ApplySavedNumbers(IEnumerable<int> savedNumbers)
    {
        foreach (SelectableButton btn in buttons)
        {
            if (savedNumbers.Contains(btn.value))
            {
                btn.SetState(true);
            }
        }
        ShowResult();
    }
}
