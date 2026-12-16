using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using VCustomComponents.Runtime;

namespace Samples
{
    public class UIManager : MonoBehaviour
    {
        private const string ViewRootName = "ViewRoot";
        
        [SerializeField]
        private ViewContainer viewContainer;
        
        public static UIManager Instance { get; private set; }
        
        private Transform _viewRoot;
        private Stack<BaseView> _viewStack;
        
        private void Awake()
        {
            if (Instance)
                return;
            
            Instance = this;
            
            DontDestroyOnLoad(this);
            
            _viewStack = new Stack<BaseView>();
            
            var views = GetComponentsInChildren<PanelRenderer>(true);
            foreach (var view in views)
            {
                view.transform.SetParent(GetViewParent());    
            }
            
            VRegionManager.Init(views);
        }
        
        public void PushView<T>() where T : BaseView => PushView(viewContainer.GetView<T>());
        public void PushView(Type viewType)
        {
            if (!typeof(BaseView).IsAssignableFrom(viewType))
            {
                Debug.LogError($"{viewType} does not inherit from {nameof(BaseView)}");
                return;
            }
            
            PushView(viewContainer.GetView(viewType));
        }
        
        private void PushView(BaseView prefab)
        {
            if (_viewStack.TryPeek(out var previousView))
                previousView.RootElement.SetDisplay(false);
            
            var viewBase = Instantiate(prefab, GetViewParent());
            _viewStack.Push(viewBase);
            
            VRegionManager.AddView(viewBase.GetComponent<PanelRenderer>());
        }
        
        public bool TryPopView(BaseView view)
        {
            if (!_viewStack.TryPeek(out var top) || top != view)
                return false;
            
            return PopTopView();
        }
        
        public bool PopTopView()
        {
            if (!_viewStack.TryPop(out var view))
                return false;
            
            if (_viewStack.TryPeek(out var currentView))
                currentView.RootElement.SetDisplay(true);
            
            VRegionManager.RemoveView(view.GetComponent<PanelRenderer>());
            
            Destroy(view.gameObject);
            
            return true;
        }
        
        private Transform GetViewParent()
        {
            if (!_viewRoot)
                _viewRoot = new GameObject(ViewRootName).transform;
            
            return _viewRoot;
        }
    }
}
