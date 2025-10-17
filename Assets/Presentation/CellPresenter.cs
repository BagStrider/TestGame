using System;
using Domain;
using Application;
using MessagePipe;
using UnityEngine;
using VContainer;

namespace Presentation
{
    public class CellPresenter : IDisposable
    {
        [Inject] private ICellViewConfig _cellViewConfig;
        [Inject] private IPlacementRules _rules;
        [Inject] private ISubscriber<CellHoveredEvent> _hoverSubscriber;
        [Inject] private ISubscriber<CellClickedEvent> _clickSubscriber;
        [Inject] private IPublisher<PlaceBuildingRequest> _publisher;

        private Cell _cell;
        private ICellView _view;

        private IDisposable _cellHoveredBag;
        private IDisposable _cellClickedBag;

        public void Initialize(Cell cell, ICellView view)
        {
            _cell = cell;
            _view = view;

            _cellHoveredBag = _hoverSubscriber.Subscribe(OnCellHoveredHandle);
            _cellClickedBag = _clickSubscriber.Subscribe(OnCellClickedHandle);
        }

        private void OnCellHoveredHandle(CellHoveredEvent e)
        {
            if (e.View != _view)
                return;

            bool canPlace = _rules.CanPlace(_cell);
            _view.SetColor(canPlace ? _cellViewConfig.CanPlaceColor : _cellViewConfig.DefaultColor);
        }
        private void OnCellClickedHandle(CellClickedEvent e)
        {
            if (e.View != _view)
                return;

            if (!_rules.CanPlace(_cell))
            {
                _view.SetColor(_cellViewConfig.CannotPlaceColor);
                return;
            }

            
            //Заменить на данные с селекта здания
            _publisher.Publish(new PlaceBuildingRequest
            {
                BuildingType = BuildingType.House,
                Level = new BuildingLevelData(1, 100, 10),
                X = _cell.X,
                Y = _cell.Y
            });
        }

        public void Dispose()
        {
            _cellHoveredBag?.Dispose();
            _cellClickedBag?.Dispose();
        }
    }
}
