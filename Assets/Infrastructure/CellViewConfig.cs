using Application;
using Presentation;
using UnityEngine;

namespace Infrastructure
{
    [CreateAssetMenu(fileName = nameof(CellViewConfig), menuName = "Data/" + nameof(CellViewConfig))]
    public class CellViewConfig : ScriptableObject, ICellViewConfig
    {
        public Color CanPlaceColor => _canPlaceColor;
        public Color CannotPlaceColor => _cannotPlaceColor;
        public Color DefaultColor => _defaultColor;
        public CellView CellPrefab => _cellPrefab;
        
        [SerializeField] private CellView _cellPrefab;
        [SerializeField] private Color _canPlaceColor = Color.green;
        [SerializeField] private Color _cannotPlaceColor = Color.red;
        [SerializeField] private Color _defaultColor = Color.white;
    }
}
