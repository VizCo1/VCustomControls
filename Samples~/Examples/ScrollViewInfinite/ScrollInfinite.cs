using UnityEngine;
using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;
using VCustomComponents.Runtime;

namespace Samples
{
    public class ScrollInfinite : BaseView<ScrollViewInfiniteElements>
    {
        [SerializeField]
        private VisualTreeAsset _elementToAdd;
        
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.ScrollViewInfiniteExample.BackButtonContainer.ExamplesButton.clicked += RemoveView;
            
            var viewData = new ScrollInfiniteViewData(_elementToAdd);
            
            Elements.VRegionHorizontal.RegisterCallbackOnce<VRegionInitializeEvent>(evt =>
            {
                var horizontal = evt.ViewGameObject.GetComponent<ScrollInfiniteHorizontal>();
                horizontal.InitializeData(viewData);
            });
            
            Elements.VRegionVertical.RegisterCallbackOnce<VRegionInitializeEvent>(evt =>
            {
                var vertical = evt.ViewGameObject.GetComponent<ScrollInfiniteVertical>();
                vertical.InitializeData(viewData);
            });
        }
        
        protected void OnDestroy()
        {
            Elements.ScrollViewInfiniteExample.BackButtonContainer.ExamplesButton.clicked -= RemoveView;
        }
    }
}
