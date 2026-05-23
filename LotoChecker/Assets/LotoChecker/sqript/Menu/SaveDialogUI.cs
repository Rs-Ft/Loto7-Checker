using TMPro;
using UnityEngine;

public class SaveDialogUI : MonoBehaviour
{
    [Header("UIパーツの紐付け")]
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private DataManager dataManager;

    // 呼ばれているスロット番号と保存するデータを記録する変数
    private int currentSlotIndex;
    private string currentSlotData;

    // 外部から呼ばれるメソッド
    public void OpenDialog(int slotIndex, string defaultName, string datasToSave)
    {

        //  引数をクラス内の変数へ記録する
        currentSlotIndex = slotIndex;
        currentSlotData = datasToSave;

        //  画面の文字を、そのスロット専用に書き換える
        messageText.text = $"スロット{slotIndex}に保存しますか？";
        nameInputField.text = defaultName;

        // パネルを表示する
        gameObject.SetActive(true);
    }

    /// <summary>
    /// 「保存する」が押された時の処理
    /// </summary>
    public void OnSaveButtonClicked()
    {
        //  ユーザーが新しく打ち込んだ名前を取得
        string newName = nameInputField.text;

        // 記録した番号とデータを使って manager から SaveData を呼び出す
        dataManager.SaveData(currentSlotIndex, newName, currentSlotData);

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
