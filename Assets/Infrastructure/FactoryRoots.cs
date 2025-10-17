using UnityEngine;

namespace Infrastructure
{
    public class FactoryRoots : MonoBehaviour
    {
        public Transform GridRoot => _gridRoot;
        public Transform BuildingRoot => _buildingRoot;
        
        [SerializeField] private Transform _gridRoot;
        [SerializeField] private Transform _buildingRoot;
    }
}
