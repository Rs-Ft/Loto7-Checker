using UnityEngine;
using UnityEngine.UI;

public class RestartButton : MonoBehaviour
{
    public LotoManager manager;
    private Image image;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {        
        GetComponent<Button>().onClick.AddListener(OnClick);
        image = GetComponent<Image>();
        if (image != null) image.raycastTarget = false;
    }

    // Update is called once per frame
    public void EnableButton()
    {
        if (image != null) image.raycastTarget = true;
    }
    void OnClick()
    {
        manager.RestartApp();
        if (image != null) image.raycastTarget = false;
    }
}
