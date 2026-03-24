using System.Collections;
using UnityEngine;

namespace Kernel
{
    public class PlateformTree : MonoBehaviour
    {
        public float lifTime;
        private void Awake()
        {
            HideTree();  
        }
        private void OnEnable()
        {
            // Grow the tree
            Debug.Log("IsGrowing");
        }

        private void OnDisable()
        {
            // Fade the tree
            Debug.Log("IsFadding");
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void ShowTree()
        {
            gameObject.SetActive(true);
        }
        public void HideTree()
        {
            gameObject.SetActive(false);
        }
    }
}
