using Domain;

namespace Application
{
    public interface IPlacementRules
    {
        bool CanPlace(Cell cell);
    }
}
