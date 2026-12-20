
using UnityEngine.UIElements;

public class AnimatedFoldout : VisualElement
{
    private readonly Toggle header;
    private readonly VisualElement wrapper;
    private readonly VisualElement content;

    private bool expanded;
    private bool initialized;

    public override VisualElement contentContainer => content;

    public bool value
    {
        get => expanded;
        set => SetExpanded(value);
    }

    public string text
    {
        get => header.text;
        set => header.text = value;
    }

    public VisualElement Content => content;

    public Toggle Toggle => header;

    public AnimatedFoldout(string title = "", bool initiallyExpanded = false)
    {
        AddToClassList("animated-foldout");

        header = new Toggle
        {
            text = title
        };

        header.AddToClassList("animated-foldout__header");
        hierarchy.Add(header);

        wrapper = new VisualElement();
        wrapper.AddToClassList("animated-foldout__wrapper");
        hierarchy.Add(wrapper);

        content = new VisualElement();
        content.AddToClassList("animated-foldout__content");
        wrapper.Add(content);

        expanded = initiallyExpanded;

        header.SetValueWithoutNotify(expanded);

        header.RegisterValueChangedCallback(evt =>
        {
            SetExpanded(evt.newValue);
        });

        content.RegisterCallback<GeometryChangedEvent>(evt =>
        {
            if (expanded)
                UpdateHeight();
        });

        RegisterCallback<AttachToPanelEvent>(evt =>
        {
            schedule.Execute(() =>
            {
                initialized = true;
                UpdateHeight();

                if (!expanded)
                    wrapper.style.height = 0;
            });
        });

        // Initial collapsed state.
        wrapper.style.height = 0;
    }

    public void SetExpanded(bool state)
    {
        if (expanded == state)
            return;

        expanded = state;
        header.SetValueWithoutNotify(state);

        if (!initialized)
            return;

        if (state)
        {
            // Allow layout to update before measuring.
            schedule.Execute(UpdateHeight);
        }
        else
        {
            // Capture the current rendered height.
            float currentHeight = wrapper.resolvedStyle.height;

            wrapper.style.height = currentHeight;

            schedule.Execute(() =>
            {
                if (!expanded)
                    wrapper.style.height = 0;
            });
        }
    }

    private void UpdateHeight()
    {
        if (!expanded || !initialized)
            return;

        float targetHeight = content.resolvedStyle.height;

        if (targetHeight > 0)
            wrapper.style.height = targetHeight;
    }
}
