using UnityEngine;

namespace SavingSystem
{
    namespace CheckPoint
    {
        public class Checkpoint : MonoBehaviour
        {
            public bool activated { get; private set; }
            public CheckPointManager manager;

            private void Awake()
            {
                Init_ChechPoint();
            }


            private void OnTriggerEnter(Collider other)
            {
                // Check if the player enter
                if (other.transform != manager.player) return;

                // check if this checkpoint has'n been trigerred yet, then Set this as laste check point troggered
                if (activated) return;
                // Set newCheckpiitn to activated. To avoid revers progress
                activated = true;
                var newSnapShop = new PlayerSavedData(this);
                manager.SetLastCheckpointTriggered(newSnapShop);

            }



            private void Init_ChechPoint()
            {
                SetColliderValue();
                SetComponent(); 
            }

            private void SetColliderValue()
            {
                var col = GetComponent<Collider>();
                col.isTrigger = true;
            }

            private void SetComponent()
            {
                manager = Transform.FindFirstObjectByType<CheckPointManager>();
            }
        }

    }
}

