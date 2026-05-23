using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultView : MonoBehaviour
{
    public TMP_Text resultText;

    // 未入力のときにメッセージを表示できる機能を追加（Inspectorから変更可能）
    [TextArea]
    public string emptyMessage = ($"番号を選択してください");

    private void Awake()
    {
        resultText = GetComponent<TMP_Text>();

        // 開始直後にメッセージを表示しておく機能を追加
        if (resultText != null)
        {
            resultText.text = emptyMessage;
        }
    }

    // 表示形式に書式指定を追加
    public void ShowValues(HashSet<int> values)
    {
        // 選択が0個ならメッセージを表示
        if (values.Count == 0)
        {
            resultText.text = emptyMessage;
        }
        else
        {
            var formatted = values
                .OrderBy(x => x)
                .Select(x => x.ToString("D2").PadRight(4));

            resultText.text = string.Join("", formatted);
        }
    }
}
