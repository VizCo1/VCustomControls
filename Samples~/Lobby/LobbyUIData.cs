using System;
using System.Collections.Generic;
using UnityEngine;

namespace Samples
{
    [CreateAssetMenu(fileName = "LobbyEntryData", menuName = "Scriptable Objects/LobbyEntryData")]
    public class LobbyUIData : ScriptableObject
    {
        [field: SerializeField]
        public LobbyEntryUIData[] LobbyEntryUIData { get; private set; }
        
#if UNITY_EDITOR
        private void OnEnable()
        {
            var viewTypes = new HashSet<Type>();
            foreach (var entry in LobbyEntryUIData)
            {
                var viewType = entry.ViewType;
                if (viewTypes.Add(viewType)) 
                    continue;
                
                Debug.LogError("The entries in LobbyEntryUIData cannot have the same ViewTypeName");
            }
        }
#endif
    }

    [Serializable]
    public class LobbyEntryUIData
    {
        [field: SerializeField]
        private string ViewTypeName { get; set; }
        
        [field: SerializeField]
        public string Name { get; private set; }
        
        public Type ViewType => _viewType ??= Type.GetType(ViewTypeName, true);
        
        private Type _viewType;
    }
}
