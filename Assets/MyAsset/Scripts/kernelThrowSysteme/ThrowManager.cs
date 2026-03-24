using UnityEngine;

namespace Kernel
{
    using InventorySytem;
    using PoolSystem;
    using ThrowSystem;

    public class ThrowManager : MonoBehaviour
    {
        [Header("----------Throw Values")]
        [SerializeField] float throwForce;
        [SerializeField] Transform throwPosition;


        [Header("----------References")]
        [SerializeField] Inventory inventory;
        [SerializeField] ObjectPooling objectPooling;
        [SerializeField] ThrowObject _throw;
        [SerializeField] Transform player;

        private void Start()  // Because Invetory init on awake 
        {
            objectPooling.CreatAllInvetoryItems();
            Init_SelectedKernel();
        }

        [ContextMenu("Switch")]
        public void SwitchKernel()
        {
            inventory.SwitchKernel("RedKernel");
            Init_SelectedKernel();
            
        }

        private void Init_SelectedKernel()
        {
            inventory.selectedKernel.prefabsCreated.kernelToLaunch_pf.iniTialized = false;
            inventory.selectedKernel.prefabsCreated.kernelToLaunch_pf.SelectedKernelToLauncheInInventory = inventory.selectedKernel;
            inventory.selectedKernel.prefabsCreated.kernelToLaunch_pf.objectPooling = objectPooling;
            inventory.selectedKernel.prefabsCreated.kernelToLaunch_pf.iniTialized = true;


        }

        [ContextMenu("Throw")]
        public void ThrowRequeste()
        {
            var selectedKernel = inventory.selectedKernel;  
            if (selectedKernel.totaleCollected <= 0) return;

            // Setthe object to throw
            _throw.SetSelecteedKernel(selectedKernel);

            // Get the forward direction of the player
            var throwDirection = player.transform.forward;

            // throw the selected kernel 
            _throw.Throw_(throwDirection, throwPosition.position, throwForce);

            selectedKernel.ReduceTotaleKernelSelected();

        }

    }
}
