using UnityEngine;
using UnityEngine.UIElements;

namespace Samples
{
    [RequireComponent(typeof(PanelRenderer))]
    public abstract class BaseView<T> : BaseView
    {
        protected T Elements { private set; get; }
        
        protected sealed override void InitializeElements(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements = (T)System.Activator.CreateInstance(typeof(T), rootElement, panelRenderer.visualTreeAsset);
        }
    }

    [RequireComponent(typeof(PanelRenderer))]
    public abstract class BaseView : MonoBehaviour
    {
        public VisualElement RootElement { private set; get; }
        
        protected PanelRenderer PanelRenderer { private set; get; }
        
        private int _uiVersion;
        
        protected virtual void Awake()
        {
            PanelRenderer = GetComponent<PanelRenderer>();
        }
        
        protected virtual void OnEnable()
        {
            PanelRenderer.RegisterUIReloadCallback(OnVersionedUIReload);
        }
        
        protected virtual void OnDisable()
        {
            PanelRenderer.UnregisterUIReloadCallback(OnVersionedUIReload);
        }
        
        private void OnVersionedUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            if (_uiVersion == version)
                return;
            
            _uiVersion = version;
            
            RootElement = rootElement;
            
            InitializeElements(panelRenderer, rootElement);
            OnUIReload(panelRenderer, rootElement);
        }
        
        protected abstract void InitializeElements(PanelRenderer panelRenderer, VisualElement rootElement);
        
        protected abstract void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement);
        
        public void RemoveView()
        {
            UIManager.Instance.TryPopView(this);
        }
    }
}