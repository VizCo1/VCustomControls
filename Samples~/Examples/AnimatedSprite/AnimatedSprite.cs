using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;

namespace Samples
{
    public class AnimatedSprite : BaseView<AnimatedSpriteElements>
    {
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.AnimatedSpriteLeftButton.ExamplesButton.clicked += LeftExamplesButtonOnClicked;
            Elements.AnimatedSpriteCenterButton.ExamplesButton.clicked += CenterExamplesButtonOnClicked;
            Elements.AnimatedSpriteRightButton.ExamplesButton.clicked += RightExamplesButtonOnClicked;
            Elements.AnimatedSpriteExample.BackButtonContainer.ExamplesButton.clicked += RemoveView;
        }
        
        protected void OnDestroy()
        {
            Elements.AnimatedSpriteLeftButton.ExamplesButton.clicked -= LeftExamplesButtonOnClicked;
            Elements.AnimatedSpriteCenterButton.ExamplesButton.clicked -= CenterExamplesButtonOnClicked;
            Elements.AnimatedSpriteRightButton.ExamplesButton.clicked -= RightExamplesButtonOnClicked;
            Elements.AnimatedSpriteExample.BackButtonContainer.ExamplesButton.clicked -= RemoveView;
        }
        
        private void LeftExamplesButtonOnClicked()
        {
            Elements.VAnimatedSpriteLeft.value = !Elements.VAnimatedSpriteLeft.value;
        }
        
        private void CenterExamplesButtonOnClicked()
        {
            Elements.VAnimatedSpriteMiddle.value = !Elements.VAnimatedSpriteMiddle.value;
        }
        
        private void RightExamplesButtonOnClicked()
        {
            Elements.VAnimatedSpriteRight.value = !Elements.VAnimatedSpriteRight.value;
        }
    }
}
