using UnityEngine;
using TMPro;
using System.Data;

public class SaveSlotUI : MonoBehaviour
{
    [Header("自スロットの番号")]
    [SerializeField] private int slotIndex;

    [Header("UIパーツの紐付け")]
    [SerializeField] private SaveDialogUI saveDialogUI;
    [SerializeField] private DataManager dataManager;
    [SerializeField] private LotoManager lotoManager;
    [SerializeField] private TMP_Text nameText;

    void Start()
    {
        if (nameText != null)
        {
            nameText.text = dataManager.LoadName(slotIndex);
        }

        RefreshDisplay();

        //  OnDataSaved に、CheckAndRefrash　を登録(+=)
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

    // セーブボタンが押された時に呼ばれる処理
    public void OnSaveButtonClicked()
    {
        string defaultName = dataManager.LoadName(slotIndex);

        string currentData = lotoManager.GetTicketDataForSave();

        saveDialogUI.OpenDialog(slotIndex, defaultName, currentData);
    }
}
