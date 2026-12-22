
using System.Collections;
using UnityEngine;

namespace Lab01
{
    public class Spawner : MonoBehaviour
    {
        [Header("Asteroids")]
        [SerializeField] private GameObject[] _asteroidPrefabs;
        [SerializeField] private float _asteroidInterval = 2f;

        [Header("Enemy")]
        [SerializeField] private GameObject _enemyPrefab;
        [SerializeField] private float _enemyInterval = 5f;

        [Header("Spawn")]
        [SerializeField] private Camera _spawnCamera;

        private void Start()
        {
            StartCoroutine(SpawnAsteroids());
            StartCoroutine(SpawnEnemies());
        }

        private IEnumerator SpawnAsteroids()
        {
            while (true)
            {
                if (GameManager.Instance.CurrentState == GameState.Playing)
                {
                    GameObject prefab = _asteroidPrefabs[
                        Random.Range(0, _asteroidPrefabs.Length)
                    ];

                    Instantiate(prefab, GetSpawnPosition(), Quaternion.identity);
                }

                yield return new WaitForSeconds(_asteroidInterval);
            }
        }

        private IEnumerator SpawnEnemies()
        {
            while (true)
            {
                if (GameManager.Instance.CurrentState == GameState.Playing)
                {
                    Instantiate(
                        _enemyPrefab,
                        GetSpawnPosition(),
                        Quaternion.identity
                    );
                }

                yield return new WaitForSeconds(_enemyInterval);
            }
        }

        private Vector3 GetSpawnPosition()
        {
            float randomX = Random.Range(0.05f, 0.95f);

            if (_spawnCamera == null)
                return new Vector3(Random.Range(-8f, 8f), 0f, 10f);

            Ray ray = _spawnCamera.ViewportPointToRay(
                new Vector3(randomX, 1.05f, 0f)
            );

            Plane plane = new Plane(Vector3.up, Vector3.zero);

            if (plane.Raycast(ray, out float distance))
                return ray.GetPoint(distance);

            return new Vector3(0f, 0f, 10f);
        }
    }
}
