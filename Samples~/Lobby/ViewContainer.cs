using System;
using System.Collections.Generic;
using UnityEngine;

namespace Samples
{
    [CreateAssetMenu(fileName = "ViewContainer", menuName = "Scriptable Objects/ViewContainer")]
    public class ViewContainer : ScriptableObject
    {
        [field: SerializeField]
        public BaseView[] Views { get; private set; }
        
        private readonly Dictionary<Type, BaseView> _viewDictionary = new();
        
        private void OnEnable()
        {
            _viewDictionary.Clear();
            foreach (var view in Views)
            {
                _viewDictionary.Add(view.GetType(), view);
            }
        }
        
        public BaseView GetView<T>() where T : BaseView
        {
            if (!_viewDictionary.TryGetValue(typeof(T), out var view))
                throw new Exception($"No view found for type {typeof(T)}, it must be in the ViewContainer SO");
            
            return view;
        }
        
        public BaseView GetView(Type type)
        {
            if (!_viewDictionary.TryGetValue(type, out var view))
                throw new Exception($"No view found for type {type}, it must be in the ViewContainer SO");
            
            return view;
        }
    }
}
