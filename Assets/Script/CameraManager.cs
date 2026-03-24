using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField]
    GameObject Forward_Scroler;
    [SerializeField]
    GameObject Right_Scroler;
    private void Update()
    {
        if (DimentionManager._Dimention.NavDimention == Dimention.z)
            PasseToForwardScroler();
        if (DimentionManager._Dimention.NavDimention == Dimention.x)
            PasseToRitghScroler();

    }

    private void PasseToForwardScroler()
    {
        Forward_Scroler.SetActive(true);
        Right_Scroler.SetActive(false);
    }
    private void PasseToRitghScroler()
    {
        Right_Scroler.SetActive(true);
        Forward_Scroler.SetActive(false);
    }
}
