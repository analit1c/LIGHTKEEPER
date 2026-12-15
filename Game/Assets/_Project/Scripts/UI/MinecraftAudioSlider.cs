using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

[DisallowMultipleComponent]
public class MinecraftAudioSlider : Slider
{
    private bool pointerHeld;
    private int lastSection = -1;

    public event Action SectionCrossed;

    protected override void Set(float input, bool sendCallback)
    {
        int previousSection = Mathf.Clamp(
            Mathf.FloorToInt(value * 5f), 0, 4);

        base.Set(Mathf.Clamp01(input), sendCallback);

        if (!pointerHeld || !sendCallback)
            return;

        int currentSection = Mathf.Clamp(
            Mathf.FloorToInt(value * 5f), 0, 4);

        if (lastSection < 0)
            lastSection = previousSection;

        int crossings = Mathf.Abs(currentSection - lastSection);

        for (int i = 0; i < crossings; i++)
            SectionCrossed?.Invoke();

        lastSection = currentSection;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        pointerHeld = true;
        lastSection = Mathf.Clamp(
            Mathf.FloorToInt(value * 5f), 0, 4);

        base.OnPointerDown(eventData);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);
        pointerHeld = false;
        lastSection = -1;
    }
}
