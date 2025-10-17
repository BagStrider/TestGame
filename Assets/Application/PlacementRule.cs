using Domain;

namespace Application
{
    public class PlacementRule : IPlacementRules
    {
        public bool CanPlace(Cell cell)
        {
            return cell.HasBuilding;
        }
    }
}
