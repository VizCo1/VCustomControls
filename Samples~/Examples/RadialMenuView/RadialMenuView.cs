using UnityEngine;
using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;

namespace Samples
{
    public class RadialMenuView : BaseView<RadialMenuElements>
    {
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.VRadialMenu.OnSlotClicked += OnSlotClicked;
            Elements.RadialMenuExample.BackButtonContainer.ExamplesButton.clicked += RemoveView;
        }
        
        private void OnSlotClicked(int index)
        {
            switch (index)
            {
                case 0:  
                    Debug.Log("A");
                    break;
                case 1:
                    Debug.Log("B");
                    break;
                case 2:
                    Debug.Log("C");
                    break;
                case 3:
                    Debug.Log("D");
                    break;
            }
        }
        
        protected void OnDestroy()
        {
            Elements.VRadialMenu.OnSlotClicked -= OnSlotClicked;
            Elements.RadialMenuExample.BackButtonContainer.ExamplesButton.clicked -= RemoveView;
        }
    }
}
