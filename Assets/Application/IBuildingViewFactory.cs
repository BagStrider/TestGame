using Domain;

namespace Application
{
    public interface IBuildingViewFactory
    {
        IBuildingView Create(BuildingType type, UnityEngine.Vector2 position);
    }
}
