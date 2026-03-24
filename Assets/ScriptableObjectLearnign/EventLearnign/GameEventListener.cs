using UnityEngine;
using UnityEngine.Events;
namespace ScriptableLearning
{
    public class GameEventListener : MonoBehaviour
    {
        public GameEvent gameEvent;
        public UnityEvent response;
        public void OnRaise()
        {
            Debug.Log($"Event Raised on {transform.parent}");
            response.Invoke();
        }

        private void OnEnable()
        {
            gameEvent.Register(this);
        }
        private void OnDisable()
        {
            gameEvent.Unregister(this);
        }
    }
}