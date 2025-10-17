using Application;
using Presentation;
using UnityEngine;

namespace Infrastructure
{
    [CreateAssetMenu(fileName = nameof(BuildingViewConfig), menuName = "Data/" + nameof(BuildingViewConfig))]
    public class BuildingViewConfig : ScriptableObject, IBuildingViewConfig
    {
        public BuildingView HousePrefab => _housePrefab;
        public BuildingView FarmPrefab => _farmPrefab;
        public BuildingView CavePrefab => _cavePrefab;
        
        [SerializeField] private BuildingView _housePrefab;
        [SerializeField] private BuildingView _farmPrefab;
        [SerializeField] private BuildingView _cavePrefab;
    }
}
