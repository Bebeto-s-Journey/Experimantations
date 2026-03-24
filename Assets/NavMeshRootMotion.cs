using UnityEngine;
using UnityEngine.AI;

public class NavMeshRootMotion : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform point;
    public Animator an;
    public Vector3 nep;
    public float rotatSpeed;

    private void Awake()
    {
        agent.updatePosition = false;
        agent.updateRotation = true;
    }


    private void Start()
    {
    }
    private void Update()
    {
        agent.SetDestination(point.position);
        an.SetFloat("x", agent.velocity.magnitude);
    }

    public void OnAnimatorMove()
    {
        var rootPosition = an.rootPosition;
        rootPosition.y = agent.nextPosition.y;
        transform.position = rootPosition;
        agent.nextPosition = rootPosition;
        nep = agent.nextPosition;

    }
}