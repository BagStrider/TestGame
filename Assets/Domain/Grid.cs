namespace Domain
{
    public class Grid
    {
        public int Width => _width;
        public int Height => _height;

        private int _width;
        private int _height;
        private Cell[,] _cells;
        
        public Grid(int width, int height)
        {
            _width = width;
            _height = height;
            
            _cells = new Cell[width, height];
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    _cells[x, y] = new Cell(x, y);
                }
            }
        }

        public Cell GetCell(int x, int y) => _cells[x, y];

        public bool IsCellEmpty(int x, int y)
        {
            Cell cell = GetCell(x, y);
            
            if(cell == null) return false;
            
            return cell.HasBuilding;
        }
    }
}
