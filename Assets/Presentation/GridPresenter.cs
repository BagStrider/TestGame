using System;
using System.Collections.Generic;
using Application;
using Domain;
using MessagePipe;
using VContainer;
using VContainer.Unity;
using Grid = Domain.Grid;

namespace Presentation
{
    public class GridPresenter : IInitializable, IDisposable
    {
        [Inject] private Grid _grid;
        [Inject] private IGridConfig _gridConfig;
        [Inject] private ICellViewFactory _cellViewFactory;
        [Inject] private ISubscriber<BuildingPlacedEvent> _buildingPlacedSubscriber;
        [Inject] private IObjectResolver _resolver;
        
        private readonly Dictionary<Cell, CellPresenter> _cells = new();
        private IDisposable _buildingPlacedBag;
        
        public void Initialize()
        {
            CreateGridView();
            
            _buildingPlacedBag = _buildingPlacedSubscriber.Subscribe(OnBuildingPlacedHandle);
        }

        private void CreateGridView()
        {
            for (int y = 0; y < _grid.Height; y++)
            {
                for (int x = 0; x < _grid.Width; x++)
                {
                    Cell cell = _grid.GetCell(x, y);
                    UnityEngine.Vector2 pos = new (x * _gridConfig.Spacing, y * _gridConfig.Spacing);
                    ICellView view = _cellViewFactory.Create(pos);

                    CellPresenter presenter = _resolver.Resolve<CellPresenter>();
                    presenter.Initialize(cell, view);
                    
                    _cells.Add(cell, presenter);
                }
            }
        }

        private void OnBuildingPlacedHandle(BuildingPlacedEvent e)
        {
            Cell cell = _grid.GetCell(e.X, e.Y);
            CellPresenter presenter = _cells[cell];

        }
        
        public void Dispose()
        {
            _buildingPlacedBag?.Dispose();
            foreach (CellPresenter presenter in _cells.Values)
                presenter.Dispose();
        }
    }
}
