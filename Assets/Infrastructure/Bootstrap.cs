using System;
using Application;
using MessagePipe;
using Presentation;
using VContainer;
using VContainer.Unity;

namespace Infrastructure
{
    public class Bootstrap : IStartable, IDisposable
    {
        [Inject] private GridPresenter _gridPresenter;
        [Inject] private PlaceBuildingUseCase _useCase;
        [Inject] private ISubscriber<PlaceBuildingRequest> _placeBuildingSubscriber;
        
        private IDisposable _placeBuildingBag;
        
        public void Start()
        {
            _placeBuildingBag = _placeBuildingSubscriber.Subscribe(_useCase.Execute);
            _gridPresenter.Initialize();
        }
        
        public void Dispose()
        {
            _placeBuildingBag?.Dispose();
        }
    }
}
