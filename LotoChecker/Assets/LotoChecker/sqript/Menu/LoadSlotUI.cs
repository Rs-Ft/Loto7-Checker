using System.Data;
using TMPro;
using UnityEngine;

public class LoadSlotUI : MonoBehaviour
{
    [Header("自スロットの番号")]
    [SerializeField] private int slotIndex;

    [Header("UIパーツの紐付け")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private DataManager dataManager;
    [SerializeField] private LotoManager lotoManager;
    [SerializeField] private LoadDialogUI loadDialog;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nameText.text = dataManager.LoadName(slotIndex);

        dataManager.OnDataSaved += CheckAndRefresh;
    }

    /// <summary>
    /// 自分が破棄されるとき、必ず解除(-=)する
    /// </summary>
    private void OnDestroy()
    {
        if (dataManager != null)
        {
            dataManager.OnDataSaved -= CheckAndRefresh;
        }
    }

    /// <summary>
    /// イベントを取得したときに呼ばれる処理
    /// </summary>
    private void CheckAndRefresh(int updatedSlotIndex)
    {
        //  イベントで呼ばれた番号が、自分のスロット番号と同じなら
        if (this.slotIndex == updatedSlotIndex)
        {
            //  最新の名前を読み込んで画面を更新
            RefreshDisplay();
            Debug.Log($"スロット {slotIndex} の表示をリアルタイム更新しました");
        }
    }

    /// <summary>
    /// 文字を更新する処理をまとめたメソッド
    /// </summary>
    private void RefreshDisplay()
    {
        if (nameText != null)
        {
            nameText.text = dataManager.LoadName(slotIndex);
        }
    }

    public void OnLoadButtonClicked()
    {
        // 名前を取得
        string savedName = dataManager.LoadName(slotIndex);

        //  LoadDialogUI を呼び出す
        loadDialog.OpenDialog(slotIndex, savedName);
    }
}
