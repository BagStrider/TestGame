namespace Domain
{
    public class Building
    {
        public BuildingType BuildingType => _buildingType;
        public int Level => _currentLevel;
        public int Cost => _cost;
        public int Income => _income;
        
        private int _cost;
        private int _currentLevel;
        private int _income;
        private BuildingType _buildingType; 
        
        public Building(BuildingType buildingType, BuildingLevelData levelData)
        {
            _buildingType = buildingType;
            _currentLevel = levelData.Level;
            _cost = levelData.Cost;
            _income = levelData.Income;
        }

        public void Upgrade(BuildingLevelData levelData)    
        {
            _currentLevel = levelData.Level;
            _cost = levelData.Cost;
        }
    }
}
