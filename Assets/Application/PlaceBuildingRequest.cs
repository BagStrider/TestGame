using Domain;

namespace Application
{
    public struct PlaceBuildingRequest
    {
        public BuildingType BuildingType;
        public BuildingLevelData Level;
        public int X;
        public int Y;
    }
}
