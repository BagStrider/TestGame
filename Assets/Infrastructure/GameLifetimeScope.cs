using Application;
using MessagePipe;
using Presentation;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Grid = Domain.Grid;

namespace Infrastructure
{
    public class GameLifetime : LifetimeScope
    {
        [SerializeField] private FactoryRoots _factoryRoots;
        [SerializeField] private GridConfig _gridConfig;
        [SerializeField] private CellViewConfig _cellViewConfig;
        [SerializeField] private BuildingViewConfig _buildingViewConfig;
        
        protected override void Configure(IContainerBuilder builder)
        {
            Grid grid = new Grid(_gridConfig.Width, _gridConfig.Height);
            builder.RegisterInstance<Grid>(grid);
            
            RegisterConfigs(builder);
            RegisterFactories(builder);
            
            builder.Register<PlacementRule>(Lifetime.Singleton).As<IPlacementRules>().AsSelf();
            
            RegisterEvents(builder);
            
            builder.Register<PlaceBuildingService>(Lifetime.Singleton);
            builder.Register<PlaceBuildingUseCase>(Lifetime.Singleton);
            
            builder.Register<CellPresenter>(Lifetime.Transient);
            builder.Register<GridPresenter>(Lifetime.Singleton);
            
            builder.RegisterEntryPoint<Bootstrap>();
        }

        private void RegisterFactories(IContainerBuilder builder)
        {
            builder.Register<FactoryRoots>(Lifetime.Singleton);
            builder.Register<CellViewFactory>(Lifetime.Singleton).As<ICellViewFactory>().AsSelf();
            builder.Register<BuildingViewFactory>(Lifetime.Singleton).As<IBuildingViewFactory>().AsSelf();
        }
        private void RegisterConfigs(IContainerBuilder builder)
        {
            builder.RegisterInstance(_gridConfig).As<IGridConfig>().AsSelf();
            builder.RegisterInstance(_cellViewConfig).As<ICellViewConfig>().AsSelf();
            builder.RegisterInstance(_buildingViewConfig).As<IBuildingViewConfig>().AsSelf();
        }
        private void RegisterEvents(IContainerBuilder builder)
        {
            MessagePipeOptions options = builder.RegisterMessagePipe();
            builder.RegisterMessageBroker<CellHoveredEvent>(options);
            builder.RegisterMessageBroker<CellClickedEvent>(options);
            builder.RegisterMessageBroker<PlaceBuildingRequest>(options);
            builder.RegisterMessageBroker<BuildingPlacedEvent>(options);
        }
    }
}
