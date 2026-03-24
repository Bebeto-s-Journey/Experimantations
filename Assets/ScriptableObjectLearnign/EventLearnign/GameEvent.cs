using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ScriptableLearning
{
#if UNITY_EDITOR
    [CustomEditor(typeof(GameEvent))]
    public class EventEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            GameEvent gameEvent = (GameEvent)target;
            if (GUILayout.Button("RaiseEvent"))
            {
                gameEvent.Raise();
            }
        }
    }
#endif
    [CreateAssetMenu(fileName = "GameEvent", menuName = "GameEvent/GameEvent")]
    public class GameEvent : ScriptableObject
    {
        public List<GameEventListener> events;

        public void Raise()
        {
            for (int i = events.Count - 1; i >= 0; i--)
            {
                events[i].OnRaise(); 
            }
        }
        public void Register(GameEventListener listener)
        {
            if (!events.Contains(listener))
                events.Add(listener);
        }

        public void Unregister(GameEventListener listener)
        {
            if(events.Contains(listener))
                events.Remove(listener);
        }
    }
}