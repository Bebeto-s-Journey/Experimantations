using Unity.Cinemachine;
using UnityEngine;

public class Puzzlezone : MonoBehaviour
{
    [SerializeField] CinemachineCamera _camera;

    private void Awake()
    {
        _camera.gameObject.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var follo = _camera.GetComponent<CinemachineFollow>();
            follo.FollowOffset = new Vector3(0,0, Camera.main.transform.position.z);
            _camera.Follow = other.transform;
            _camera.gameObject.SetActive(true);
            _camera.Prioritize();

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _camera.Follow = this.transform;
            _camera.gameObject.SetActive(false);
        }
    }
}


