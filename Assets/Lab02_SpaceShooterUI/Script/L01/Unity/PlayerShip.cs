
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
namespace Lab01
{
    public class PlayerShip : MonoBehaviour, IDamageable
    {

        [SerializeField] private float _speed = 10f;
        [SerializeField] private float _limitX = 8f;
        [SerializeField] private float _limitZ = 4f;
        [SerializeField] private AudioSource _shootSound;
        [SerializeField] private Camera _camera;
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _fireRate = 0.3f;
        [SerializeField] private GameObject _explosion;
        

   

        private float _nextFireTime;

        public bool IsPlayer => true;

        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing)
                return;

            Move();
            Aim();
            Shoot();
        }

        private void Move()
        {
            float x = 0;
            float z = 0;

            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) z = 1;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) z = -1;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x = -1;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x = 1;

            Vector3 movement = new Vector3(x, 0, z);

            transform.position += movement.normalized * _speed * Time.deltaTime;

            float newX = Mathf.Clamp(transform.position.x, -_limitX, _limitX);
            float newZ = Mathf.Clamp(transform.position.z, -_limitZ, _limitZ);

            transform.position = new Vector3(newX, transform.position.y, newZ);
        }

        private void Aim()
        {
            Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Plane plane = new Plane(Vector3.up, Vector3.zero);

            if (plane.Raycast(ray, out float distance))
            {
                Vector3 target = ray.GetPoint(distance);
                Vector3 direction = target - transform.position;
                direction.y = 0;

                if (direction != Vector3.zero)
                    transform.rotation = Quaternion.LookRotation(direction);
            }
        }

       private void Shoot()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            if (Mouse.current.leftButton.isPressed && Time.time >= _nextFireTime)
            {
                Instantiate(_bulletPrefab, _muzzle.position, _muzzle.rotation);
                _nextFireTime = Time.time + _fireRate;
                _shootSound.Play();
            }
        }

        public void TakeDamage(int damage)
        {
            bool wasPlaying = GameManager.Instance.CurrentState == GameState.Playing;
            GameManager.Instance.LoseLife();
            if ( wasPlaying && GameManager.Instance.CurrentState == GameState.GameOver)
            {
                Instantiate(_explosion, transform.position, Quaternion.identity);
                Destroy(gameObject);
            }    


        }

    }
}
