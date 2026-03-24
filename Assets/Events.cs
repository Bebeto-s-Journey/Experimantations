namespace LeukEventSystem
{
    using UnityEngine;
    using System.Collections.Generic;

    using System;

    public enum EventType
    {
        AddItime 
    }

    // Needs to passe parametter. 
    public class Events : MonoBehaviour
    {
        public static Events _event;
        private Dictionary<EventType, Action> allEvents;

        private void Awake()
        {
            _event = this;
            allEvents = new Dictionary<EventType, Action>();
        }


        /// <summary>
        /// Registrer a new event 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="action"></param>
        /// <returns>Return true if the event succesfully registred</returns>
        public bool Register(EventType type, Action action)
        {
            if (!Existe(type))
            {
                allEvents[type] = action;
                return true;
            }
            return false;
        }
        /// <summary>
        /// Unregistrer a new event 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="action"></param>
        /// <returns>Return true if the event succesfully registred</returns>
        public bool Unregister(EventType type)
        {
            if (Existe(type))
            {
                allEvents.Remove(type);
                return true;
            }
            return false;
        }


        /// <summary>
        /// Fire action 
        /// </summary>
        /// <param name="actionTypeTofire">Action type to fire</param>
        /// <returns></returns>
        public bool FireEvent(EventType actionTypeTofire)
        {
            if (allEvents.TryGetValue(actionTypeTofire, out Action action))
            {
                action?.Invoke();
                return true;
            }
            return false;
        }

        private bool Existe(EventType type)
        {
             return allEvents.ContainsKey(type);
        }
    }
}