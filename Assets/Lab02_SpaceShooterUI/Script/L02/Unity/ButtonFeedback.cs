using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lab02
{
    public class ButtonFeedback : MonoBehaviour, IPointerDownHandler
    {
        public void OnPointerDown(PointerEventData eventData)
        {
            transform.DOKill(true);
            transform.DOPunchScale(Vector3.one * 0.1f, 0.2f, 5, 0.5f).SetUpdate(true);
        }
    }
}