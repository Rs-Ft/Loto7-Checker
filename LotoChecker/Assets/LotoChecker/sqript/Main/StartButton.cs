using UnityEngine;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    public LotoManager lotoManager; // LotoManager ‚Ì•Ï” manager ‚ğéŒ¾
    public MenuManager menuManager;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        lotoManager.CheckResults();
    }
}