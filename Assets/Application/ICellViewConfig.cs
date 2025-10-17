namespace Application
{
    public interface ICellViewConfig
    {
        UnityEngine.Color CanPlaceColor { get; }
        UnityEngine.Color CannotPlaceColor { get; }
        UnityEngine.Color DefaultColor { get; }
    }
}
