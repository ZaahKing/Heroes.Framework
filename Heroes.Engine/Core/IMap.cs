namespace Heroes.Engine.Core;

public interface IMap
{
    public ICell this[IPosition position] { get; }

    public ICell GetCell(IPosition position);

    void ChangeLandscape(IPosition position, ILandscape landscape);

    void MoveItem(IItem item, IPosition newPosition);
}
