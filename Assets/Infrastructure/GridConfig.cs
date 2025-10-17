using Application;
using UnityEngine;

namespace Infrastructure
{
    [CreateAssetMenu(fileName = nameof(GridConfig), menuName = "Data/" + nameof(GridConfig))]
    public class GridConfig : ScriptableObject, IGridConfig
    {
        public int Width => _width;
        public int Height => _height;
        public float Spacing => _spacing;
        
        [SerializeField] private int _width;
        [SerializeField] private int _height;
        [SerializeField] private float _spacing;
    }
}
