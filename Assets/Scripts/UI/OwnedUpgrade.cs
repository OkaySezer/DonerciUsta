using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Dükkanın altındaki küçük kutucuk: bu güçlendirme kaçıncı seviyede? Hiç alınmadıysa soluk görünür.
public class OwnedUpgrade : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private GameObject badge;      // sağ alttaki seviye rozeti
    [SerializeField] private TMP_Text levelLabel;

    public Upgrade Upgrade { get; private set; }

    public void Show(Upgrade upgrade)
    {
        Upgrade = upgrade;
        icon.sprite = upgrade.Icon;
        Refresh();
    }

    public void Refresh()
    {
        int level = Upgrade.CurrentLevel;
        icon.color = level > 0 ? Color.white : new Color(1f, 1f, 1f, 0.3f);
        badge.SetActive(level > 0);
        levelLabel.text = level.ToString();
    }

    // Yeni seviye gelince büyüyüp yerine otursun.
    public IEnumerator Pop()
    {
        Refresh();
        yield return UiAnim.Run(0.35f, t => transform.localScale = Vector3.one * Mathf.LerpUnclamped(1.7f, 1f, UiAnim.Bounce(t)));
    }
}
