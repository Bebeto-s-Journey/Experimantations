

namespace ScriptableLearning
{
    using System;
    // https://youtu.be/raQ3iHhE_Kk?si=F7G6jDxevEGVQ911
    using UnityEngine;

    [CreateAssetMenu(fileName = "FloatVariable", menuName = "GlobalVariable/FloatVariable")]
    public class FloatReferance  : ScriptableObject
    {
        public float value; 
    }


    [Serializable]
    public class FloatVariable
    {
        public bool useContant = true;
        public float constantValue;
        public FloatReferance variable;

        public float value { get { return useContant ? constantValue : variable.value; } }
    }
}
