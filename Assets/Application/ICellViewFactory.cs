namespace Application
{
    public interface ICellViewFactory
    {
        ICellView Create(UnityEngine.Vector2 position);
    }
}
