using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;

namespace Samples
{
    public class ScrollAnimated : BaseView<ScrollViewAnimatedElements>
    {
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.ScrollViewAnimatedExample.BackButtonContainer.ExamplesButton.clicked += RemoveView;
        }
        
        protected void OnDestroy()
        {
            Elements.ScrollViewAnimatedExample.BackButtonContainer.ExamplesButton.clicked -= RemoveView;
        }
    }
}
