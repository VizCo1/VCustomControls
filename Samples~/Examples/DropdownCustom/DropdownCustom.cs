using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;

namespace Samples
{
    public class DropdownCustom : BaseView<DropdownCustomElements>
    {
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.ExampleDropdownCustom.BackButtonContainer.ExamplesButton.clicked += RemoveView;
        }
        
        protected void OnDestroy()
        {
            Elements.ExampleDropdownCustom.BackButtonContainer.ExamplesButton.clicked -= RemoveView;
        }
    }
}
