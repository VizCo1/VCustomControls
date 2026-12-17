using UnityEngine;
using UnityEngine.UIElements;

namespace VCustomComponents.Runtime
{
    [UxmlElement]
    public partial class VRegion : VisualElement
    {
        public static readonly string VRegionClass = "region";
        
        [Header(nameof(VRegion))]
        [UxmlAttribute]
        public GameObject VisualTreeAssetPrefab { get; private set; }
        
        public VRegion()
        {
            AddToClassList(VRegionClass);
            RegisterCallback<AttachToPanelEvent>(AttachedToPanel);
            RegisterCallback<DetachFromPanelEvent>(DetachedFromPanel);
        }
        
        private void DetachedFromPanel(DetachFromPanelEvent evt)
        {
            if (IsEditorOrPreview())
                return;
            
            if (!VRegionManager.RemoveRegionView(VisualTreeAssetPrefab))
                return;
            
            UnregisterCallback<DetachFromPanelEvent>(DetachedFromPanel);
        }
        
        private void AttachedToPanel(AttachToPanelEvent evt)
        {
            if (IsEditorOrPreview())
                return;
            
            if (!VisualTreeAssetPrefab)
                return;
            
            // We want to add the view in AttachToPanel, but we have to wait 1 frame
            schedule.Execute(AddViewDelayed);
            
            UnregisterCallback<AttachToPanelEvent>(AttachedToPanel);
        }
        
        private void AddViewDelayed()
        {
            VRegionManager.AddRegionView(VisualTreeAssetPrefab, this);
        }
        
        private bool IsEditorOrPreview()
        {
#if UNITY_EDITOR
            var rootName = panel?.visualTree?.name;
            return !Application.isPlaying || panel?.contextType == ContextType.Editor || rootName != null && rootName.Contains("unity-panel");
#else
            return false;
#endif
        }
    }
}