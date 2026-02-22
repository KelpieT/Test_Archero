using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private Rigidbody _rb;
    private float _speed;
    protected float _damage;
    private float _lifeTime = 10f;
    private float _timer;

    public void Init(float speed, float damage)
    {
        _speed = speed;
        _damage = damage;
    }

    private void FixedUpdate()
    {
        Move();
        _timer += Time.fixedDeltaTime;
        if (_timer > _lifeTime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(ConstParams.TAG_ENEMY))
        {
            ColideWithEnemy(other);
            return;
        }
        else if (other.gameObject.CompareTag(ConstParams.TAG_WALL))
        {
            ColideWithWall(other);
            return;
        }
    }

    private void ColideWithWall(Collider other)
    {
        Destroy(gameObject);
    }

    private void ColideWithEnemy(Collider other)
    {
        IDamageble damageble;
        if (other.TryGetComponent<IDamageble>(out damageble))
        {
            damageble.TakeDamage(_damage);
            Destroy(gameObject);
        }
    }

    private void Move()
    {
        _rb.linearVelocity = transform.forward * _speed;
    }

}
