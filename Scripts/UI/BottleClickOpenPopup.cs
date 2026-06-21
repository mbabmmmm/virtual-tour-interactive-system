using UnityEngine;

public class BottleClickOpenPopup : MonoBehaviour
{
    [SerializeField] private BottlePopupController popupController;

    [TextArea(3, 10)]
    [SerializeField] private string introText = "这是一个瓷瓶的介绍文本。";

    private void OnMouseDown()
    {
        if (popupController == null) return;
        popupController.Open(gameObject, introText);
    }
}