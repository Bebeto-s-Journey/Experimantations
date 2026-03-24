using System;
using System.Collections.Generic;
using ThrowSystem;
using UnityEngine;
using UnityEngine.UIElements;
using Kernel;


    [CreateAssetMenu(fileName = "KernelType" , menuName = "ScriptableObject / KernelType", order = 1)]
public class TreeKernel : ScriptableObject
{
    public string Id;
    public Image icone;
    public int totaleCollected;
    public PrefabsCreated prefabsCreated = new PrefabsCreated();
    public GameObject kernelToLaunch;
    public GameObject plateformTree;
    public void ReduceTotaleKernelSelected(int amount = 1)
    {
        totaleCollected -= amount;         
    }
    public void AddTotaleKernelSelected(int amount = 1)
    {
        totaleCollected += amount;         
    }

}

public class PrefabsCreated
{
    public KernelToLaunch kernelToLaunch_pf;
    public List<PlateformTree> plateformTrees_pf = new List<PlateformTree>();
}