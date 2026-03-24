using System;
using UnityEngine;

namespace ThrowSystem
{
    using InventorySytem;
    using Kernel;

    /// <summary>
    /// Take a kernele to launch pool it and throw it. 
    /// This class juste manipulate a KenernelTo launch, 
    /// witch is the kernel that the character hold and throw.
    /// </summary>
    public class ThrowObject  : MonoBehaviour
    {

        public TreeKernel currentKernel;

        private void Awake()
        {
        }

        public void Throw_(Vector3 throwDirection, Vector3 throwPosition, float throwForce)
        {
            var SelectedKernel = currentKernel.prefabsCreated.kernelToLaunch_pf;
            SelectedKernel.SetKernelPosition(throwPosition);
            SelectedKernel.ShowKernel();
            SelectedKernel.kernelRb.AddForce(throwDirection.normalized * throwForce, ForceMode.Impulse);
        }

        public void SetSelecteedKernel(TreeKernel _currentKernel)
        {
            currentKernel = _currentKernel;
        }



    }
}
