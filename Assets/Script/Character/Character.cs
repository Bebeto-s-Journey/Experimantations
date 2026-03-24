using System;
using Unity.VisualScripting;
using UnityEngine;

public class Character : MonoBehaviour
{
    int maxBounces = 5;
    float skinWidth = 0.015f;
    Collider colider;

    private void Start()
    {
        colider = GetComponent<Collider>();
    }

    private Vector3 CollideAndSlide(Vector3 currentVelocity, Vector3 currentPos, int depth)
    {
        if(depth >= maxBounces) return Vector3.zero;


        Bounds colBounds = colider.bounds;
        colBounds.Expand(-2 * skinWidth);

        float distance = currentVelocity.magnitude + skinWidth;


        return currentVelocity;
        
    }

    public class Geek
    {
        private string[] values = new string[3];
        public string  this[ int index]
        {
            get
            {
                return values[index];
            }
            set
            {
                values[index] = value;
            }
        }
    }
}
