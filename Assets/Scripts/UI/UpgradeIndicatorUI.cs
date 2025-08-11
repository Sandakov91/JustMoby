using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeIndicatorUI : MyMono
{
    [SerializeField] private Image image;
    [SerializeField] private Color inactiveColor;
    [SerializeField] private Color pendingColor;
    [SerializeField] private Color activeColor;

    public void ResetColor() => image.color = inactiveColor;
    public void SetPendingColor() => image.color = pendingColor;
    public void SetActiveColor() => image.color = activeColor;
}
