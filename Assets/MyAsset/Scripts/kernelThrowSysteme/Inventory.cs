using System.Collections.Generic;
using UnityEngine;


namespace InventorySytem
{
    public class Inventory : MonoBehaviour
    {
        Dictionary<string, TreeKernel> inventoryItems = new Dictionary<string, TreeKernel>();

        public InventoryData data;
        public TreeKernel selectedKernel {  get; private set; }
        public int totaleNumberOfkernelSelected { get; private set; }

        private void Awake()
        {
            Init_Inventory();
        }

        private void Init_Inventory()
        {
            inventoryItems.Clear();  
            for (int i = 0; i < data.treeKernels.Count; i++)
                inventoryItems.Add(data.treeKernels[i].Id, data.treeKernels[i]);

            // Set Kernel selected
            selectedKernel = Found("GreenTree");

            // Set total number of selectedKernel 
            SetNumberCollected();

        }

        public void SwitchKernel(string id)
        {
            // Switch selectedKernel to the kernel selected by the plyer
            var _kernelSelected = Found(id);

            // Reasigne selectedKernelVakues
            UpdateSelectedKernelValues(_kernelSelected);

        }
        public void AddOnInventory()
        {

        }

        private void UpdateSelectedKernelValues(TreeKernel selectedTreeKerel)
        {
            selectedKernel = selectedTreeKerel;
            SetNumberCollected();
        }

        private void SetNumberCollected()
        {
            // set the totale number of kernel from the selectedKernel instance
            totaleNumberOfkernelSelected = selectedKernel.totaleCollected;
        }
        public TreeKernel Found(string id)
        {
            if (inventoryItems.ContainsKey(id))
            {
                inventoryItems.TryGetValue(id, out var kernel);
                return kernel;
            }
            else
            {
                Debug.Log($"Invetory don't have {id} as key");
            }
            return null;
        }


    }


}