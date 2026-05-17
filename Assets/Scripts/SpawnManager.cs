using UnityEngine;

  public class SpawnManager : MonoBehaviour
  {
      public GameObject playerPrefab;
      public Transform spawnPoint;

      void Start()
      {
          SpawnPlayer();
      }

      void SpawnPlayer()
      {
          Instantiate(playerPrefab, spawnPoint.position, spawnPoint.rotation);
      }
  }