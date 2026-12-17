using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;

namespace Samples
{
    public class EnumDropdownCustom : BaseView<EnumDropdownCustomElements>
    {
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.ExampleEnumDropdownCustom.BackButtonContainer.ExamplesButton.clicked += RemoveView;
        }
        
        protected void OnDestroy()
        {
            Elements.ExampleEnumDropdownCustom.BackButtonContainer.ExamplesButton.clicked -= RemoveView;
        }
    }
}
