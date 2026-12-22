
using UnityEngine;

namespace Lab01
{
    public class Asteroid : MonoBehaviour, IDamageable
    {
        [SerializeField] private float _speed = 3f;
        [SerializeField] private int _health = 2;
        [SerializeField] private AudioClip _explodeSound;
        [SerializeField] private GameObject _explosion;
        [SerializeField] private int _score = 10;
        [SerializeField] private float _collisionDistance = 1.5f;
        private bool _isDestroyed = false;

        public bool IsPlayer => false;

        private Transform _player;

        private void Start()
        {
            PlayerShip player = FindFirstObjectByType<PlayerShip>();

            if (player != null)
                _player = player.transform;
        }

        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing)
                return;

            transform.position +=
                Vector3.back * _speed * Time.deltaTime;

            if (_player != null)
            {
                float distance = Vector3.Distance(
                    transform.position,
                    _player.position
                );

                if (distance <= _collisionDistance)
                {
                    _player.GetComponent<IDamageable>().TakeDamage(1);
                    Destroy(gameObject);
                    return;
                }
            }

            if (transform.position.z < -15f)
                Destroy(gameObject);
        }

        public void TakeDamage(int damage)
        {
            _health -= damage;
            if (_isDestroyed)
                return;
            if (_health <= 0)
            {
                _isDestroyed = true;
                Instantiate(_explosion, transform.position, Quaternion.identity);                         
                GameManager.Instance.AddScore(_score);
                Destroy(gameObject);
                AudioSource.PlayClipAtPoint(_explodeSound, transform.position);
            }
        }
    }
}
