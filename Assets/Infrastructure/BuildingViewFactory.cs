using Application;
using Domain;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Infrastructure
{
    public class BuildingViewFactory : IBuildingViewFactory
    {
        [Inject] private BuildingViewConfig _config;
        [Inject] private FactoryRoots _factoryRoots;
        [Inject] private IObjectResolver _resolver;
        
        public IBuildingView Create(BuildingType type, Vector2 position)
        {
            IBuildingView view;

            switch (type)
            {
                case BuildingType.House:
                    view = _resolver.Instantiate(
                        _config.HousePrefab,
                        position, Quaternion.identity, _factoryRoots.BuildingRoot);
                    break;
                
                case BuildingType.Farm:
                    view = _resolver.Instantiate(
                        _config.FarmPrefab,
                        position, Quaternion.identity, _factoryRoots.BuildingRoot);
                    break;
                
                case BuildingType.Cave:
                    view = _resolver.Instantiate(
                        _config.CavePrefab,
                        position, Quaternion.identity, _factoryRoots.BuildingRoot);
                    break;
                
                default:
                    view = _resolver.Instantiate(
                        _config.HousePrefab,
                        position, Quaternion.identity, _factoryRoots.BuildingRoot);
                    break;
            }
            
            _resolver?.Inject(view);
            
            return view;
        }
    }
}
