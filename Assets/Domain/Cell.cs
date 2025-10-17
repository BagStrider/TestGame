namespace Domain
{
    public class Cell
    {
        public int X => _x;
        public int Y => _y;
        public Building Building => _building;
        public bool HasBuilding => _building != null;
        
        private int _x;
        private int _y;
        private Building _building;
        
        public Cell(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public void PlaceBuilding(Building building)
        {
            _building = building;
        }

        public void RemoveBuilding()
        {
            _building = null;
        }
    }
}
