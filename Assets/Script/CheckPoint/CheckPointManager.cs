using System;
using System.Collections;
using UnityEngine;


namespace SavingSystem
{
    namespace CheckPoint
    {
        public class CheckPointManager : MonoBehaviour   // A manager should only manipulate data between 2 or more script. i don't respected here.
        {

            [SerializeField] float respowningTime = 1;
            // for beste use it must be equale to the time taken to resete all data ( loading time)1
            public Action<PlayerSavedData> OnRespowningPlayerToLateSavedPoint;
            public Action<PlayerSavedData> OnPlayerRespownToTheLastSavedoint;
            private PlayerSavedData savedData;
            public Transform player; // use the player type insted of the player tranform 
            /// <summary>
            /// Set the last checkpoint for the player to respown to on death.
            /// </summary>
            /// <param name="newCheckPoint"></param>
            public void SetLastCheckpointTriggered(PlayerSavedData newCheckPoint)
            {
                // set currente new checpoint
                savedData = newCheckPoint;

            }

            [ContextMenu("Respown player To LastCheckPoint")]
            /// <summary>
            /// Respown the player to the last checkpoitn and restore he's data
            /// </summary>
            public void RespownPlayer() // Should be in he's own scrip. 
            {
                if (!savedData.isCrested)
                {
                    Debug.LogWarning("CheckpointManager last savedCheckpoint is null");
                    return;
                }
                // Send OnRespowningPlayerToLateSavedPoint  => to play particle effect and other things
                OnRespowningPlayerToLateSavedPoint?.Invoke(savedData);

                // respown the player to the last checkpoint on death 
                StartCoroutine(RespowningPlayer());

            }

            private IEnumerator RespowningPlayer()
            {
                // respowning logic : fade screen of whatever
                yield return new WaitForSeconds(respowningTime);
                player.position = savedData.lastChecPoint.transform.position;
                OnPlayerRespownToTheLastSavedoint?.Invoke(savedData);

            }




        }

        /// <summary>
        /// A snapeshop of the player data and the last check point trigerred
        /// </summary>
        public struct PlayerSavedData
        {
            // public float health;
            public Checkpoint lastChecPoint;
            public bool isCrested;

            public PlayerSavedData(Checkpoint newCheckpoint)
            {
                this.lastChecPoint = newCheckpoint;
                isCrested = true;
            }

            // ther state we may need to restore

        }
    }
}
