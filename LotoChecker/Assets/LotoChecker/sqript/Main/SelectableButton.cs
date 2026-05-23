using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SelectableButton : MonoBehaviour
{
    public int value;           // 固定値
    public bool isSelected;     // ON/OFF状態

    private Image image;
    public ButtonGroup group;

    void Awake()
    {
        group = GetComponentInParent<ButtonGroup>();
        image = GetComponent<Image>();

        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    // クリックされたときに見た目と状態を操作するメソッド -> 上限の確認を追加( group.CanSelectMore() )で確認　-> 押した際に UI にリアルタイム表示される処理を追加
    private void OnClick()
    {
        if (!isSelected)    // OFF -> ON のタイミングでチェック
        {
            // 親( group.CanSelectMore() )で選択可能か判定する。上限なら処理をストップ
            if (!group.CanSelectMore())
            {
                Debug.Log($"これ以上選択できません！（上限到達）");
                return;
            }
        }
        isSelected = !isSelected;   // トグル切り替え
        image.color = isSelected ? Color.green : Color.white;   // 見た目変更

        // 状態が変更した時に、親に view の更新を依頼
        group.ShowResult();

        Debug.Log($"[Button:{gameObject.name}] value = {value}, state = {isSelected}");
    }

    // 外部からボタンの状態を操作できるパブリックメソッド
    public void SetState(bool state)
    {
        isSelected = state;
        image.color = isSelected ? Color.green : Color.white;
    }
}
