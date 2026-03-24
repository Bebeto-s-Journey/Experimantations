using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class HeadLook : MonoBehaviour
{
    private void OnEnable()
    {
        GameInputs.OnRightStickMoved += Look_canceled;
    }

    private void Look_canceled()
    {
        transform.position = transform.parent.parent.position + new Vector3(0, .5f, 10);
        Debug.Log(transform.parent.parent.name);
    }

    private float y;
    private float x;
    private void Update()
    {
        MoveTarget(GameInputs._GameInputs.Inputs.CharacterControle.Look.ReadValue<Vector2>());
   
    }
    private void MoveTarget(Vector2 dir)
    {
        var newPosition = Vector3.zero;

       
        newPosition = new Vector3(transform.position.x + dir.x, transform.position.y + dir.y, transform.position.z);
        if (dir.x != 0 & dir.y != 0 )
        {
        if (newPosition.x <= 3f && newPosition.y <= 4 && newPosition.x >= -3f && newPosition.y >= -4)
        {
            transform.position = newPosition;
        }

        }

    }
}
