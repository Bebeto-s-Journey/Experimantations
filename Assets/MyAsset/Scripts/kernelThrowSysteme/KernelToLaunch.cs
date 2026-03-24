using UnityEngine;

namespace Kernel
{
    using PoolSystem;
    using Unity.VisualScripting;

    public class KernelToLaunch : MonoBehaviour
    {

        public string grownGroundTag = "FertileGround";
        public Rigidbody kernelRb {  get; private set; }

        public TreeKernel SelectedKernelToLauncheInInventory;
        public ObjectPooling objectPooling;
        public bool iniTialized = false;


        private void Start()
        {
            kernelRb = GetOrAddRb(transform);
            HideKernel();
        }


        private void OnCollisionEnter(Collision collision)
        {
            if(!iniTialized) return;
            if (collision.transform.CompareTag(grownGroundTag) & SelectedKernelToLauncheInInventory.prefabsCreated.kernelToLaunch_pf == this ) 
            {
                var tree = objectPooling.GetTree(SelectedKernelToLauncheInInventory.prefabsCreated.plateformTrees_pf);

                var growPosition = collision.GetContact(0).point;
                HideKernel();
                tree.SetPosition(growPosition);
                tree.ShowTree();
                Debug.Log("KernelHitGround");

            }
        }

        private Rigidbody GetOrAddRb(Transform t)
        {
            var rb = t.GetComponent<Rigidbody>();
            if (rb == null) rb = t.AddComponent<Rigidbody>();  
            return rb;  
        }

        public void ShowKernel()
        {
            gameObject.SetActive(true);
        }
        public void HideKernel()
        {
            gameObject.SetActive(false);
        }


        public void SetKernelPosition(Vector3 newPosition)
        {
            transform.position = newPosition;    
        }


    }
}
