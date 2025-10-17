using System.Collections.Generic;
using Domain;
using UnityEngine;

namespace Infrastructure
{
    [CreateAssetMenu(fileName = nameof(BuildingLevelsConfig), menuName = "Data/"+nameof(BuildingLevelsConfig))]
    public class BuildingLevelsConfig : ScriptableObject
    {
        public BuildingType Type => _buildingType;
        public List<BuildingLevelData> Levels => _levels;
        
        [SerializeField] private BuildingType _buildingType;
        [SerializeField] private List<BuildingLevelData> _levels = new();
    }
}
