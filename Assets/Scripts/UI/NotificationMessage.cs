using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotificationMessage : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Image backgroundImage;

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void SetMessage(string message)
    {
        messageText.text = message;
        if (messageText.preferredWidth > backgroundImage.rectTransform.sizeDelta.x)
        {
            backgroundImage.rectTransform.sizeDelta = new Vector2(messageText.preferredWidth + 100, backgroundImage.rectTransform.sizeDelta.y);
        }
    }
}