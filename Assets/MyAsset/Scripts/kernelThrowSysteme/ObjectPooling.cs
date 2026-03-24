using System.Collections.Generic;
using UnityEngine;


namespace PoolSystem
{
    using Kernel;
    public class ObjectPooling : MonoBehaviour
    {

        [SerializeField] InventoryData inventoryData;
        [SerializeField] int maxItemOfEachTypeToCreat;

        public static ObjectPooling Insctance;
        // Intanciate AllItems in iventoryData 

        private void Awake()
        {
            Insctance = this;
        }

        [ContextMenu("Create")]
        public void CreatAllInvetoryItems()
        {
            var items = inventoryData.treeKernels; 
            

            // creating items
            for (int i = 0; i < items.Count; ++i)
            {
                // Create the game objects that hold items
                var treeRoot = new GameObject();
                treeRoot.name = items[i].Id;
                treeRoot.transform.parent = transform;


                //Generat kernelToLaunch
                var newItem = Instantiate(items[i].kernelToLaunch, Vector3.zero, Quaternion.identity);
                 newItem.transform.parent = treeRoot.transform;
                items[i].prefabsCreated.kernelToLaunch_pf = newItem.transform.GetComponent<KernelToLaunch>();


                var _items = new GameObject();
                _items.name = items[i].Id + " items";
                _items.transform.parent = treeRoot.transform;
                // generate PlateformeTree
                for (int j = 0; j < maxItemOfEachTypeToCreat; ++j)
                {
                    var nexPlateforme = Instantiate(items[i].plateformTree, Vector3.zero, Quaternion.identity);
                    nexPlateforme.transform.parent = _items.transform;
                    
                    items[i].prefabsCreated.plateformTrees_pf.Add(nexPlateforme.GetComponent<PlateformTree>());
                }
            }
        }
         
        public PlateformTree GetTree(List<PlateformTree> plateformTree)
        {
            foreach (var item in plateformTree)
            {
                if (!item.gameObject.activeSelf)
                {
                    return item;
                }
            }
            return null;
        }
        /*public KernelType GetObjectOfType(KernelType kernelType)
        {
            // return the specifique plateformeTree  
        }*/
    }

}