using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PotionDragObject : MonoBehaviour
{
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private Image _image;

    private CustomerZone _tempCustomerZone;

    private PosionsShopComponent _posionsShopComponent;

    private Coroutine _dragProcces;

    private int[] _potion;

    public void Bind(PosionsShopComponent posionsShopComponent)
    {
        _posionsShopComponent = posionsShopComponent;
    }

    public void ShowAndStartDrag(int[] potion)
    {
        SoundsManager.PlaySound("Batle");

        _potion = potion;

        gameObject.SetActive(true);

        Material mat = _image.material;
        Color _lastColor = Color.clear;

        for (int i = 0; i < _potion.Length; i++)
        {
            if (_potion[i] == 0)
            {
                mat.SetColor("_Color" + (i + 1), _lastColor);
            }
            else
            {
                _lastColor = _posionsShopComponent.GetEffectColor(_potion[i]);
                mat.SetColor("_Color" + (i + 1), _lastColor);
            }
        }

        _rectTransform.SetAsLastSibling();
        _dragProcces = StartCoroutine(DragProcces());
    }
    private IEnumerator DragProcces()
    {
        bool isDragging;
        Vector2 inputPosition;

        while (true)
        {
            isDragging = false;
            inputPosition = Vector2.zero;

#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetMouseButton(0))
            {
                isDragging = true;
                inputPosition = Input.mousePosition;
            }
#else
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
                {
                    isDragging = true;
                    inputPosition = touch.position;
                }
            }
#endif

            if (!isDragging)
            {
                if (_tempCustomerZone != null)
                {
                    if (_tempCustomerZone.TrySell(_potion))
                    {
                        Hide();
                    }
                    else
                    {
                        _posionsShopComponent.RemoveTempPotion(_potion);
                    }
                }
                else
                {
                    _posionsShopComponent.RemoveTempPotion(_potion);
                }
                yield break;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _rectTransform.parent as RectTransform,
                inputPosition,
                Camera.main,
                out Vector2 localPoint
            );

            _rectTransform.localPosition = localPoint;

            yield return null;
        }
    }
    public void Hide()
    {
        gameObject.SetActive(false);
        if (_dragProcces != null)
        {
            StopCoroutine(_dragProcces);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<CustomerZone>(out CustomerZone customer))
        {
            _tempCustomerZone = customer;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<CustomerZone>(out CustomerZone customer))
        {
            _tempCustomerZone = null;
        }
    }
}
