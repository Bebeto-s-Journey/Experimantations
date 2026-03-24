using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class GHSVector : MonoBehaviour
{
    DVector2 pos = new DVector2(42,26);
    Vector2 unityVector = new Vector2(42,26);
    public int runned;

    [SerializeField]
    Transform targetPosition;

    private void Start()
    {
         /*  Debug.Log($"My Vector Magnitude { pos.Magnitude } ");
           Debug.Log($"Unity Vector Magnitude { unityVector.magnitude * unityVector.magnitude}");
           Debug.Log($"MY Distance { DVector2.Distance(1, pos.Magnitude) }");
           Debug.Log($"UNITY didtance { Vector2.Distance(new Vector2(0,1), unityVector) }");*/

        Apply();

    }


    private void Apply()
    {
        float length = Vector3.Distance(transform.position, targetPosition.position);

        transform.position = new Vector3( transform.position.x + length, transform.position.y + length, transform.position.z + length);
    }
    private void Update()
    {
        runned = GHSMath.runnede;
    }

    private static void BEE()
    {
       // DVector2 bee = new DVector2(2, 2) + 2 ;   
    }

}

public static class GHSMath
{

   
    public static int runnede;
    public static float SquareRoot(float v)
    {
        float rightNumber = 0;
        for (float i = 0; i <= 100; i += 0.0001f)
        {
            runnede++;
            if (Proxi(i*i, v))
            {
                rightNumber = i;
                Debug.Log("RightNimberFound");
                break;
            }
        }
        return rightNumber;
    }


    private static float tolerance = 0.01f;
    public static bool Proxi(float a, float b)
    {
        if (Absolute(a - b) <= Absolute(tolerance))
        {
            return true;
        }
        return false;

    }
    public static float Absolute(float a)
    {
        if (a < 0)
         return a*(-1);
        if (a > 0)
         return a;

        return 0;
    }
    public static float Power(float v)
    {
        return v * v; 
    }

}

/*
 * calculat the magnitude
Two - dimensional space: Use the formula | v | = √(x ^ 2 + y ^ 2).
Three - dimensional space: Use the formula | V | = √(x ^ 2 + y ^ 2 + z ^ 2).*/
public struct DVector2 
{
    float x, y; 
    public float Magnitude => (x * x + y * y);
    public DVector2(float x, float y)
    {
        this.x = x;
        this.y = y;
    }
    public DVector2(float x, float y, float bee)
    {
        this.x = x;
        this.y = y;
    }

    public static DVector2 operator +(DVector2 v1, DVector2 v2)
    {
        return Add(v1, v2);
    }
    public static DVector2 operator -(DVector2 v1, DVector2 v2)
    {
        return Substract(v1, v2);
    }
    public static DVector2 operator *(DVector2 v1, float fee) 
    {
        return Scale(v1, fee);
    }

    private static DVector2 Scale(DVector2 v1, float fee)
    {
        return new DVector2( v1.x * fee, v1.y * fee ); 
    }
    private static DVector2 Add(DVector2 vec1, DVector2 vec2)
    {
        return new DVector2(vec1.x + vec2.x, vec1.y + vec2.y);
    }
    private static DVector2 Substract(DVector2 vec1, DVector2 vec2)
    {
        return new DVector2(vec1.x - vec2.x, vec1.y - vec2.y);
    }

    public static float Distance(float magnA, float magneB)  // bad   formula should use vector instead of float
    {
        return magnA - magneB;
    }
       


}