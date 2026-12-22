
using UnityEngine;

namespace Lab01
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float _speed = 15f;
        [SerializeField] private float _lifeTime = 3f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private float _hitDistance = 1f;

        private bool _isTargetPlayer;

        private void Start()
        {
            Destroy(gameObject, _lifeTime);
        }

        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing)
            {
                Destroy(gameObject);
                return;
            }

            transform.position +=
                transform.forward * _speed * Time.deltaTime;
        }

        public void SetTargetPlayer(bool isTargetPlayer)
        {
            _isTargetPlayer = isTargetPlayer;
        }

        private void OnTriggerEnter(Collider other)
        {
            IDamageable target =
                other.GetComponentInParent<IDamageable>();

            if (target == null)
                return;

            if (target.IsPlayer != _isTargetPlayer)
                return;

            float distance = Vector3.Distance(
                transform.position,
                other.ClosestPoint(transform.position)
            );

            if (distance <= _hitDistance)
            {
                target.TakeDamage(_damage);
                Destroy(gameObject);
            }
        }
    }
}
