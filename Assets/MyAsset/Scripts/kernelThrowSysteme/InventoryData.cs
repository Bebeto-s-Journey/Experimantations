using System.Collections.Generic;
using UnityEngine;
using ThrowSystem;


    [CreateAssetMenu(fileName = "InvetoryData", menuName = "ScriptableObject / InvetoryData", order = 1)]
    public class InventoryData : ScriptableObject
    {
        public List<TreeKernel> treeKernels = new List<TreeKernel>();

    }
