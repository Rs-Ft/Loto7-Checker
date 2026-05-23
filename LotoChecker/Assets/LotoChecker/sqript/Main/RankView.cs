using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankView : MonoBehaviour
{
    [Header("順位表示用の設定")]
    public Image rankImage; //  絵を切り替えるターゲット
    public Sprite[] rankSprites;    // 画像格納用の配列
    public TMP_Text rankText;
    public Image image;
    public LotoManager lotoManager;

    [Header("該当がない場合のメッセージ")]
    public string loseMessge = "該当なし";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rankImage = GetComponent<Image>();
        if (rankImage != null)rankImage.enabled = false;
        rankText = GetComponentInChildren<TMP_Text>();

        if (rankText != null) rankText.text = "";
        if (rankImage != null) rankImage.enabled = false;
    }

    // 順位を表示する
    public void ShowRank(int rank)
    {
        // エラーチェック
        if (rank < 0 || rankSprites == null || rank >= rankSprites.Length)
        {
            if (rankImage != null) rankImage.enabled = false;
            if (rankText != null) rankText.text = "Error";
            return;
        }

        if (rank == 0)
        {
            if (rankImage != null) rankImage.enabled = false;
            if (rankText != null) rankText.text = loseMessge;
            return;
        }

        if (rankText != null) rankText.text = "";
        if (rankImage != null)
        {
            Color c = rankImage.color;
            c.a = 1;
            rankImage.color = c;

            rankImage.sprite = rankSprites[rank];
            rankImage.enabled = true;
        }      
    }

    // 順位表示をリセットする
    public void ClearResult()
    {
        Color c = rankImage.color;
        c.a = 0;
        rankImage.color = c;

        if (rankImage != null) rankImage.enabled = false;
        if (rankText != null) rankText.text = "";
    }

}
