using UnityEngine;
using UnityEngine.Pool;

// 탄환을 ObjectPool로 재사용해 발사한다. 발사하는 쪽은 Fire만 호출하면 된다.
public class BulletSpawner : MonoBehaviour
{
    [SerializeField] private Bullet _bulletPrefab;
    // 탄환의 피격·만료 이펙트를 재생해 줄 스포너 (탄환 생성 시 전달)
    [SerializeField] private SpriteEffectSpawner _spriteEffectSpawner;
    // 탄환 스프라이트를 눕힐 각도의 기준 (탄환 생성 시 전달)
    [SerializeField] private Transform _cameraTransform;

    [Header("탄환 풀")]
    [SerializeField] private int _poolDefaultCapacity = 10;
    [SerializeField] private int _poolMaxSize = 20;

    private ObjectPool<Bullet> _bulletPool;

    private void Awake()
    {
        _bulletPool = new ObjectPool<Bullet>(CreateBullet, OnGetBullet, OnReleaseBullet, OnDestroyBullet,
            true, _poolDefaultCapacity, _poolMaxSize);
    }

    // direction은 길이가 1인 방향 벡터를 넘긴다.
    public void Fire(Vector3 startPosition, Vector3 direction, IncrementalNumber damage, bool isPiercing,
        float lifeTime, WeaponData weaponData)
    {
        Bullet bullet = _bulletPool.Get();
        bullet.Launch(startPosition, direction, damage, isPiercing, lifeTime, weaponData);
    }

    private Bullet CreateBullet()
    {
        Bullet bullet = Instantiate(_bulletPrefab);
        bullet.Initialize(_bulletPool.Release, _spriteEffectSpawner, _cameraTransform);
        return bullet;
    }

    private void OnGetBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(true);
    }

    private void OnReleaseBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }

    private void OnDestroyBullet(Bullet bullet)
    {
        Destroy(bullet.gameObject);
    }
}
