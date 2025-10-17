using Application;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Infrastructure
{
    public class CellViewFactory : ICellViewFactory
    {
        [Inject] private CellViewConfig _config;
        [Inject] private FactoryRoots _factoryRoots;
        [Inject] private IObjectResolver _resolver;
        
        public ICellView Create(Vector2 position)
        {
            ICellView view = _resolver.Instantiate(_config.CellPrefab, position, Quaternion.identity, _factoryRoots.GridRoot);
            
            _resolver?.Inject(view);
            
            return view;
        }
    }
}
