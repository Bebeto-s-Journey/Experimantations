using System;
using UnityEngine;
using static PlayerMovement;

public enum Dimention
{
    x,
    z,
}
public class DimentionManager : MonoBehaviour
{
   
    public Dimention NavDimention;
    public static DimentionManager _Dimention;

    public event EventHandler<Dimention> DimentionSwitched;

    private void Awake()
    {
        _Dimention = this;
    }
    private void Start()
    {
        NavDimention = Dimention.z;
        GameInputs.OnSwitchButtonPressed += SwitchDimention;
    }

    public bool IsOnXy { get { return NavDimention == Dimention.x; } }
    public bool IsOnXz { get { return NavDimention == Dimention.z; } }

    private void SwitchDimention()
    {
        if (NavDimention == Dimention.x)
        {
            NavDimention = Dimention.z;
            DimentionSwitched?.Invoke(this, NavDimention);
            return;
        }
        if (NavDimention == Dimention.z)
        {
            NavDimention = Dimention.x;
            DimentionSwitched?.Invoke(this, NavDimention);
        }

    }
}
