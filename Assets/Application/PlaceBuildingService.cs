using Domain;

namespace Application
{
    public class PlaceBuildingService
    {
        private Grid _grid;
        
        public PlaceBuildingService(Grid grid)
        {
            _grid = grid;
        }
        
        public bool TryPlace(Building building, int x, int y)
        {
            if (!_grid.IsCellEmpty(x,y)) return false;

            Cell cell = _grid.GetCell(x, y);
            cell.PlaceBuilding(building);
            return true;
        }
    }
}
