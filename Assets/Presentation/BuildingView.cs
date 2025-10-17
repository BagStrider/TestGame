using Application;
using UnityEngine;

namespace Presentation
{
    public class BuildingView : MonoBehaviour, IBuildingView
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;

        public void SetSpriteToGhost()
        {
            _spriteRenderer.color = new Color(1f, 1f, 1f, .5f);
        }
        public void SetSpriteToNormal()
        {
            _spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
        }
    }
}
