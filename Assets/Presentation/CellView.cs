using Application;
using MessagePipe;
using UnityEngine;
using VContainer;

namespace Presentation
{
    public class CellView : MonoBehaviour, ICellView
    {
        [Inject] private IPublisher<CellHoveredEvent> _hoverPublisher;
        [Inject] private IPublisher<CellClickedEvent> _clickPublisher;
        
        [SerializeField] private SpriteRenderer _spriteRenderer;
        
        private void OnMouseEnter()
        {
            _hoverPublisher.Publish(new CellHoveredEvent {View = this});
        }
        private void OnMouseDown()
        {
            _clickPublisher.Publish(new CellClickedEvent {View = this});
        }

        public void SetColor(Color color)
        {
            _spriteRenderer.color = color;
        }
    }
}
