using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;

namespace Samples
{
    public class RegionView : BaseView<RegionElements>
    {
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.ExampleRegion.BackButtonContainer.ExamplesButton.clicked += RemoveView;
        }
        
        private void OnDestroy()
        {
            Elements.ExampleRegion.BackButtonContainer.ExamplesButton.clicked -= RemoveView;
        }
    }
}
