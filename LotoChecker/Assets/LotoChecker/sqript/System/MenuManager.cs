using UnityEngine;
using UnityEngine.UI;
using static MenuManager;

public class MenuManager : MonoBehaviour
{
    public enum UIState
    {
        Closed,
        Menu,
        Save,
        Load
    }

    [Header("Panels")]
    public GameObject menuPanel;    // 作成した SavePanel をセットする
    public GameObject savePanel;
    public GameObject loadPanel;
    public CanvasGroup mainUI;

    UIState state = UIState.Closed;

    void Awake()
    {
        UpdateUI(); // 起動時に状態を反映
    }

    private void UpdateUI()
    {
        // nullチェック
        if (menuPanel == null || savePanel == null || loadPanel == null)
        {
            Debug.Log("Panel が Inspector で設定されていません");
            return;
        }

        bool isMenuOpen = state != UIState.Closed;

        // MenuはSave/Loadの親として常に状態制御
        menuPanel.SetActive(isMenuOpen);

        savePanel.SetActive(state == UIState.Save);
        loadPanel.SetActive(state == UIState.Load);

        mainUI.interactable = !isMenuOpen;
        mainUI.blocksRaycasts = !isMenuOpen;
    }

    //  MENU が押されたら呼ばれる
    public void ToggleMenu()
    {
        state = (state == UIState.Closed)
            ? UIState.Menu
            : UIState.Closed;

        UpdateUI();
    }

    // SAVE が押されたら呼ばれる
    public void OpenSave()
    {
        state = UIState.Save;
        UpdateUI();
    }

    // LOAD が押されたら呼ばれる
    public void OpenLoad()
    {
        state = UIState.Load;
        UpdateUI();
    }
}
