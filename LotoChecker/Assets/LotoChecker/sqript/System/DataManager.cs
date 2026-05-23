using System;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    //  イベントアナウンス用の変数を設定
    public event Action<int> OnDataSaved;

    // セーブデータを保存する処理
    // 引数: スロット番号、名前、数字のデータ（文字列）
    public void SaveData(int slotIndex, string saveName, string numbersData)
    {
        PlayerPrefs.SetString("SaveName_" + slotIndex, saveName);
        PlayerPrefs.SetString("SaveData_" + slotIndex, numbersData);
        PlayerPrefs.Save();

        Debug.Log($"スロット {slotIndex} に {saveName} として保存しました");

        //  保存が完了したら Invoke(通知) する
        //  ? をつけてエラー回避
        OnDataSaved?.Invoke(slotIndex);
    }

    // 名前を読み込む処理（スロットUIの表示用）
    public string LoadName(int slotIndex)
    {
        // データがない場合は、デフォルト名を返す "Save 1"
        return PlayerPrefs.GetString("SaveNeme_" + slotIndex, "Save " + slotIndex);
    }

    // 数字のデータを読み込む処理
    public string LoadNumbersData(int slotIndex)
    {
        return PlayerPrefs.GetString("SaveData_" + slotIndex, "");
    }
}
