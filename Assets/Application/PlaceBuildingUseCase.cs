using Domain;
using MessagePipe;

namespace Application
{
    public class PlaceBuildingUseCase
    {
        private PlaceBuildingService _placeBuildingService;
        private IPublisher<BuildingPlacedEvent> _publisher;

        public PlaceBuildingUseCase(PlaceBuildingService placeBuildingService, IPublisher<BuildingPlacedEvent> publisher)
        {
            _placeBuildingService = placeBuildingService;
            _publisher = publisher;
        }
        
        public void Execute(PlaceBuildingRequest request)
        {
            Building building = new (request.BuildingType, request.Level);

            if (!_placeBuildingService.TryPlace(building, request.X, request.Y))
            {
                // event BuildingCannotPlacedEvent
                return;
            }
            
            _publisher.Publish(new BuildingPlacedEvent { Building = building, X = request.X, Y = request.Y });
        }
    }
}
