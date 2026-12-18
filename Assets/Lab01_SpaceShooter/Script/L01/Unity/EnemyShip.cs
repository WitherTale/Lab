
using UnityEngine;

namespace Lab01
{
    public class EnemyShip : MonoBehaviour, IDamageable
    {
        [SerializeField] private float _speed = 3f;
        [SerializeField] private int _health = 3;
        [SerializeField] private int _score = 100;
        [SerializeField] private AudioSource _shootSound;
        [SerializeField] private AudioClip _explodeSound;
        [SerializeField] private GameObject _explosion;
        private PlayerShip _player;
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _fireRate = 2f;
        private bool _isDestroyed = false;
        private float _nextFireTime;

        public bool IsPlayer => false;
        private void Start()
        {
            _player = FindFirstObjectByType<PlayerShip>();
        }
        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing)
                return;

            Move();
            Shoot();
        }

        private void Move()
        {
            transform.position += Vector3.back * _speed * Time.deltaTime;

            if (transform.position.z < -10)
                Destroy(gameObject);
        }

        private void Shoot()
        {
            
            if (_player == null || _muzzle == null || _bulletPrefab == null)
                return;

            if (Time.time >= _nextFireTime)
            {
                Vector3 direction = _player.transform.position - _muzzle.position;

                GameObject bullet = Instantiate(
                    _bulletPrefab,
                    _muzzle.position,
                    Quaternion.LookRotation(direction)
                );

                bullet.GetComponent<Bullet>().SetTargetPlayer(true);

                _nextFireTime = Time.time + _fireRate;
                _shootSound.Play();
            }
        }

        public void TakeDamage(int damage)
        {
            if (_isDestroyed)
                return;
            _health -= damage;
            
            if (_health <= 0)
            {
                _isDestroyed = true;
                AudioSource.PlayClipAtPoint(_explodeSound, transform.position);
                Instantiate(_explosion, transform.position, Quaternion.identity);
                GameManager.Instance.AddScore(_score);
                Destroy(gameObject);
            }
        }
    }
}
