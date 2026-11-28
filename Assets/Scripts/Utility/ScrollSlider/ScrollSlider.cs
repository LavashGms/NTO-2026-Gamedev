using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class ScrollSlider : MonoBehaviour
{
    [SerializeField] RectTransform scrollSlider;
    [SerializeField] RectTransform sliderBackGround;

    public RectTransform observedTransform;
    public float maxElements;
    public float borderValue;
    public float elementsDefaultPos;
    public float elementsDistance;
    public float minSliderScale;

    public HideSliderOptions hideOptions = HideSliderOptions.HideAllParts;
    public ResetSliderOptions resetOptions = ResetSliderOptions.SavePositionOnResetting;

    private bool sliderScrollOrder;
    private float sliderScrollFactor;

    private int buttonsSrollingSide;
    public int buttonsScrollingSpeed;

    private float listSliderScrollingFactor;

    private float maxSliderPos;
    public float distanceToSliderStart
    {
        get { return maxSliderPos - scrollSlider.anchoredPosition.y; }
    }
    public float distanceToListStart
    {
        get { return observedTransform.anchoredPosition.y - elementsDefaultPos; }
    }

    private float minSliderPos; 
    public float distanceToSliderEnd
    {
        get { return scrollSlider.anchoredPosition.y - minSliderPos; }
    }
    public float distanceToListEnd
    {
        get { return elementsDefaultPos + (maxSliderPos - minSliderPos) * listSliderScrollingFactor - observedTransform.anchoredPosition.y; }
    }

    public Action onClick = () => { };
    public Action onRelease = () => { };

    public void InitSlider(RectTransform observedTransform, float maxElements, float borderValue, float elementsDistance, float elementsDefaultPos, float minSliderScale = 50)
    {
        this.observedTransform = observedTransform;
        this.maxElements = maxElements;
        this.borderValue = borderValue;
        this.elementsDistance = elementsDistance;
        this.elementsDefaultPos = elementsDefaultPos;
        this.minSliderScale = minSliderScale;
    }

    public void SetSlider(int currentElements)
    {
        if (currentElements <= borderValue)
        {
            HideSlider();
            observedTransform.anchoredPosition = new Vector2(observedTransform.anchoredPosition.x, elementsDefaultPos);
        }
        else
        {
            if (currentElements > maxElements)
                maxElements = currentElements;
            ShowSlider();
            scrollSlider.sizeDelta = new Vector2(scrollSlider.sizeDelta.x, sliderBackGround.sizeDelta.y - 10 - ((sliderBackGround.sizeDelta.y - minSliderScale) / (maxElements - borderValue)) * (currentElements - borderValue));
            maxSliderPos = (sliderBackGround.sizeDelta.y - 10) / 2f - scrollSlider.sizeDelta.y / 2f;
            minSliderPos = (sliderBackGround.sizeDelta.y - 10) / -2f + scrollSlider.sizeDelta.y / 2f;
            listSliderScrollingFactor = ((currentElements - borderValue) * elementsDistance) / (maxSliderPos - minSliderPos);
            scrollSlider.anchoredPosition = new Vector2(scrollSlider.anchoredPosition.x, maxSliderPos - (observedTransform.anchoredPosition.y - elementsDefaultPos) / listSliderScrollingFactor);

            switch (resetOptions)
            {
                case ResetSliderOptions.FollowToListEnd:
                    SetNewSliderPosition(minSliderPos);
                    break;
                case ResetSliderOptions.FollowToListStart:
                    SetNewSliderPosition(maxSliderPos);
                    break;
            }
        }
    }

    public void NormalizePosition()
    {
        if (scrollSlider.gameObject.activeSelf)
        {
            if (scrollSlider.anchoredPosition.y >= maxSliderPos)
                scrollSlider.anchoredPosition = new Vector3(scrollSlider.anchoredPosition.x, maxSliderPos, 0);
            else if (scrollSlider.anchoredPosition.y <= minSliderPos)
                scrollSlider.anchoredPosition = new Vector3(scrollSlider.anchoredPosition.x, minSliderPos, 0);
            observedTransform.anchoredPosition = new Vector2(observedTransform.anchoredPosition.x, elementsDefaultPos + (maxSliderPos - scrollSlider.anchoredPosition.y) * listSliderScrollingFactor);
        }
        else
            observedTransform.anchoredPosition = new Vector2(observedTransform.anchoredPosition.x, elementsDefaultPos);
    }

    private void Update()
    {
        if (scrollSlider.gameObject.activeSelf)
        {
            if (sliderScrollOrder && RectTransformUtility.ScreenPointToLocalPointInRectangle(gameObject.transform as RectTransform, Mouse.current.position.ReadValue(), null, out Vector2 canvasPosition))
                SetNewSliderPosition(canvasPosition.y + sliderScrollFactor);
            else if (buttonsSrollingSide != 0)
                SetNewSliderPosition(scrollSlider.anchoredPosition.y + buttonsScrollingSpeed * buttonsSrollingSide);
            else
                scrollSlider.anchoredPosition = new Vector2(scrollSlider.anchoredPosition.x, maxSliderPos - (observedTransform.anchoredPosition.y - elementsDefaultPos) / listSliderScrollingFactor);
        }
    }

    private void SetNewSliderPosition(float newYPos)
    {
        if (newYPos >= maxSliderPos)
            scrollSlider.anchoredPosition = new Vector3(scrollSlider.anchoredPosition.x, maxSliderPos, 0);
        else if (newYPos <= minSliderPos)
            scrollSlider.anchoredPosition = new Vector3(scrollSlider.anchoredPosition.x, minSliderPos, 0);
        else
            scrollSlider.anchoredPosition = new Vector3(scrollSlider.anchoredPosition.x, newYPos, 0);
        observedTransform.anchoredPosition = new Vector2(observedTransform.anchoredPosition.x, elementsDefaultPos + (maxSliderPos - scrollSlider.anchoredPosition.y) * listSliderScrollingFactor);
    }

    public void SetSliderScrollPermision(bool order)
    {
        if (order && RectTransformUtility.ScreenPointToLocalPointInRectangle(gameObject.transform as RectTransform, Mouse.current.position.ReadValue(), null, out Vector2 canvasPosition))
            sliderScrollFactor = scrollSlider.anchoredPosition.y - canvasPosition.y;
        sliderScrollOrder = order;
        if (order)
            onClick();
        else
            onRelease();
    }

    public void SetSliderScrollingByButtons(int side) => buttonsSrollingSide = side;

    public enum HideSliderOptions
    {
        HideAllParts,
        HideWithoutBackGround
    }

    public enum ResetSliderOptions
    {
        SavePositionOnResetting,
        FollowToListEnd,
        FollowToListStart,
    }

    public void HideSlider()
    {
        if (hideOptions == HideSliderOptions.HideAllParts)
            gameObject.SetActive(false);
        else
            scrollSlider.gameObject.SetActive(false);
    }

    public void ShowSlider()
    {
        scrollSlider.gameObject.SetActive(true);
        gameObject.SetActive(true);
    }
}