using System;
using UnityEngine;

namespace Domain
{
    [Serializable]
    public class BuildingLevelData
    {
        public int Level => _level;
        public int Cost => _cost;
        public int Income => _income;
        
        [SerializeField] private int _level;
        [SerializeField] private int _cost;
        [SerializeField] private int _income;

        public BuildingLevelData(int level, int cost, int income)
        {
            _level = level;
            _cost = cost;
            _income = income;
        }
    }
}
