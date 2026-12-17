using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using VCustomComponents.Runtime;

namespace Samples
{
    [AutoStaticsCleanup]
    public partial class UIManager : MonoBehaviour
    {
        private const string ViewRootName = "ViewRoot";
        
        [SerializeField]
        private ViewContainer viewContainer;
        
        public static UIManager Instance { get; private set; }
        
        private Transform _viewRoot;
        private Scene? _viewRootScene;
        private Stack<BaseView> _viewStack;
        
        private void Awake()
        {
            PanelRenderer[] views;
            
            if (Instance)
            {
                if (Instance == this) 
                    return;
                
                // Pass views to the persistent UIManager
                views = GetComponentsInChildren<PanelRenderer>(true);
                foreach (var view in views)
                {
                    view.transform.SetParent(GetViewParent());
                }
                
                VRegionManager.Init(views);
                Destroy(gameObject);
                
                return;
            }
            
            Instance = this;
            
            DontDestroyOnLoad(this);
            
            SceneManager.sceneUnloaded += OnSceneUnloaded;
            
            _viewStack = new Stack<BaseView>();
            
            views = GetComponentsInChildren<PanelRenderer>(true);
            foreach (var view in views)
            {
                view.transform.SetParent(GetViewParent());    
            }
            
            VRegionManager.Init(views);
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
                SceneManager.sceneUnloaded -= OnSceneUnloaded;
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
        
        private void OnSceneUnloaded(Scene scene)
        {
            if (_viewRootScene != scene)
                return;
            
            _viewStack.Clear();
            _viewRoot = null;
            _viewRootScene = null;
            
            VRegionManager.Init(Array.Empty<PanelRenderer>());
        }
        
        private Transform GetViewParent()
        {
            if (_viewRoot) 
                return _viewRoot;
            
            _viewRoot = new GameObject(ViewRootName).transform;
            _viewRootScene = _viewRoot.gameObject.scene;
            
            return _viewRoot;
        }
    }
}