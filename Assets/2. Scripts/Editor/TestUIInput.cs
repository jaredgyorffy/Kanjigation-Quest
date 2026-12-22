using UnityEngine;
using UnityEngine.UIElements;

public class UIDebugger : MonoBehaviour
{
    [SerializeField] private UIDocument document;

    private void OnEnable()
    {
        VisualElement root = document.rootVisualElement;

        root.RegisterCallback<PointerDownEvent>(
            OnPointerDown, TrickleDown.TrickleDown);

        root.RegisterCallback<PointerUpEvent>(
            OnPointerUp, TrickleDown.TrickleDown);

        root.RegisterCallback<ClickEvent>(
            OnClick, TrickleDown.TrickleDown);
    }

    private void OnDisable()
    {
        VisualElement root = document.rootVisualElement;

        root.UnregisterCallback<PointerDownEvent>(
            OnPointerDown, TrickleDown.TrickleDown);

        root.UnregisterCallback<PointerUpEvent>(
            OnPointerUp, TrickleDown.TrickleDown);

        root.UnregisterCallback<ClickEvent>(
            OnClick, TrickleDown.TrickleDown);
    }

    private void OnPointerDown(PointerDownEvent evt)
    {
        Debug.Log(
            $"[{document.name}] DOWN | " +
            $"Target: {evt.target} | " +
            $"Current: {evt.currentTarget} | " +
            $"Position: {evt.position}"
        );
    }

    private void OnPointerUp(PointerUpEvent evt)
    {
        Debug.Log(
            $"[{document.name}] UP | " +
            $"Target: {evt.target}"
        );
    }

    private void OnClick(ClickEvent evt)
    {
        Debug.Log(
            $"[{document.name}] CLICK | " +
            $"Target: {evt.target}"
        );
    }
}