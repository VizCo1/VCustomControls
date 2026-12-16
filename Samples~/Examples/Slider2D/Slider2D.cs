using UnityEngine;
using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;

namespace Samples
{
    public class Slider2D : BaseView<Slider2DElements>
    {
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.VSlider2D.RegisterValueChangedCallback(OnSlider2DValueChanged);
            Elements.ExampleSlider2D.BackButtonContainer.ExamplesButton.clicked += RemoveView;
        }
        
        protected void OnDestroy()
        {
            Elements.VSlider2D.UnregisterValueChangedCallback(OnSlider2DValueChanged);
            Elements.ExampleSlider2D.BackButtonContainer.ExamplesButton.clicked -= RemoveView;
        }
        
        private void OnSlider2DValueChanged(ChangeEvent<Vector2> evt)
        {
            Debug.Log(evt.newValue);
        }
    }
}
