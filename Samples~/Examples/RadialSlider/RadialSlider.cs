using System;
using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;

namespace Samples
{
    public class RadialSlider : BaseView<RadialSliderElements>
    {
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.ExampleRadialSlider.BackButtonContainer.ExamplesButton.clicked += RemoveView;
        }

        private void OnDestroy()
        {
            Elements.ExampleRadialSlider.BackButtonContainer.ExamplesButton.clicked -= RemoveView;
        }
    }
}
