using UnityEngine;
using Unity.Cinemachine;
using LeukEventSystem;

public class DirectionalDollyController : MonoBehaviour
{

    private void OnDisable()
    {
        Events._event.Unregister(LeukEventSystem.EventType.AddItime);

    }
    private void OnEnable()
    {
        Events._event.Register(LeukEventSystem.EventType.AddItime, () => { Debug.Log("Add item rased"); });
    }

}
