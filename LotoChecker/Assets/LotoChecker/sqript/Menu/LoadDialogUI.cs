using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class LoadDialogUI : MonoBehaviour
{
    [Header("UIパーツの紐付け")]
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private DataManager dataManager;
    [SerializeField] private LotoManager lotoManager;

    // 変数
    private int currentSlotIndex;

    // 外部から呼ばれるメソッド
    public void OpenDialog(int slotIndex, string savedName)
    {
        currentSlotIndex = slotIndex;

        messageText.text = $"スロット{slotIndex}\n{savedName}\nをロードしますか？";

        gameObject.SetActive(true);
    }

    /// <summary>
    /// 「Load」が押された時の処理
    /// </summary>
    public void OnLoadButtonClicked()
    {
        // スロットの数字データを取得 DataManager =>
        string loadedData = dataManager.LoadNumbersData(currentSlotIndex);

        // 取得した情報を渡す => LotoManater
        lotoManager.LoadTicketDataFromSave(loadedData);

        CloseDialog();
    }

    /// <summary>
    /// 「やめる」が押された時の処理
    /// </summary>
    public void OnCancelButtonClicked()
    {
        CloseDialog();
    }

    private void CloseDialog()
    {
        gameObject.SetActive(false);
    }
}
