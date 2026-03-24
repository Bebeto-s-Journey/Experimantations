using System.Collections.Generic;
using UnityEngine;
using ScriptableLearning;
public class DotProductTeste : MonoBehaviour
{
    public enum EvaluatioType { Single, Multyple }
    public EvaluatioType evaluationType;
    [SerializeField] List<Transform> points;
    [SerializeField] Transform current;
    [SerializeField] FloatVariable range;
    [SerializeField] float dot;
    [SerializeField] GameEvent events;
    [SerializeField] Vector3 dir;
    void OnTriggerStay(Collider other)
    {
        if(evaluationType == EvaluatioType.Single)
        {
            dir = (points[0].position - current.position).normalized; // Its better to alculate the direction vector not normalize the position vector like this Vector3.Dot(current.forward, point[0].position.normalize);
            dir.y = 0;  
            dot = Vector3.Dot(current.forward, dir);

            if (range.value < dot)
            {
                points[0].gameObject.SetActive(false);
            }else
            {
                points[0].gameObject.SetActive(true);
                events.Raise();
            }
        }
        else
        {
            foreach(var point in points)
            {
                dir = (point.position - current.position).normalized;
                dir.y = 0;

                dot = Vector3.Dot(current.forward, dir);

                if (range.value < dot)
                {
                    point.gameObject.SetActive(true);
                }
                else
                {
                    point.gameObject.SetActive(false);
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (evaluationType == EvaluatioType.Single)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(current.forward, dir);
            Gizmos.DrawSphere(current.forward, 0.5f);
            Gizmos.DrawSphere(dir, 0.5f);
        }

    }
}
