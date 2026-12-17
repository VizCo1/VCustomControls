using UnityEngine;
using UnityEngine.UIElements;
using UserInterfaceGenerator.Runtime;

namespace Samples
{
    public class LobbyView : BaseView<LobbyElements>
    {
        [SerializeField]
        private LobbyUIData lobbyUIData;
        
        [SerializeField]
        private int _columns = 4;
        
        protected override void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
        {
            Elements.LobbyList.BindCell = BindCell;
            
            var rows = Mathf.CeilToInt(lobbyUIData.LobbyEntryUIData.Length / (float)_columns);
            
            var cellIndex = 0;
            var grid = new int[rows, _columns];
            for (var y = 0; y < grid.GetLength(0); y++)
            {
                for (var x = 0; x < grid.GetLength(1); x++)
                {
                    if (cellIndex >= lobbyUIData.LobbyEntryUIData.Length)
                    {
                        grid[y, x] = -1;
                        continue;
                    }
                    
                    grid[y, x] = cellIndex++;
                }
            }
            
            Elements.LobbyList.BindToGrid(grid);
        }
        
        private void BindCell(VisualElement visualElement, int index)
        {
            if (index == -1)
                return;
            
            var button = visualElement.Q<Button>();
            
            button.UnregisterCallback<ClickEvent, int>(OnCellClicked);
            button.RegisterCallback<ClickEvent, int>(OnCellClicked, index);
            
            button.text = lobbyUIData.LobbyEntryUIData[index].Name;
        }
        
        private void OnCellClicked(ClickEvent evt, int index)
        {
            if (index == -1)
                return;
            
            var type = lobbyUIData.LobbyEntryUIData[index].ViewType;
            
            UIManager.Instance.PushView(type);
        }
    }
}
