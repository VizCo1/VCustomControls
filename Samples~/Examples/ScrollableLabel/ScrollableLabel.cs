using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;

namespace Samples
{
    public class ScrollableLabel : BaseView<ScrollableLabelElements>
    {
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.ScrollableLabelExample.BackButtonContainer.ExamplesButton.clicked += RemoveView;
        }
        
        protected void OnDestroy()
        {
            Elements.ScrollableLabelExample.BackButtonContainer.ExamplesButton.clicked -= RemoveView;
        }
    }
}
