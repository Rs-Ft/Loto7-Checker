using UnityEngine;
using UnityEngine.UI;

public class SaveButton : MonoBehaviour
{
    public MenuManager manager;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    // Update is called once per frame
    void OnClick()
    {
        manager.OpenSave();
    }
}
