using UnityEngine;

// 사거리 안의 Enemy Layer 적 중 가장 가까운 적을 타겟으로 정하고, 일정 간격으로 탄환을 발사한다.
// 탄환 생성과 재사용은 BulletSpawner가 맡는다.
public class PlayerAutoAttack : MonoBehaviour
{
    // 한 번에 감지할 수 있는 최대 적 수 (탐색 결과를 담는 배열 크기)
    private const int MAX_DETECT_COUNT = 16;

    [SerializeField] private PlayerWeapon _playerWeapon;
    [SerializeField] private BulletSpawner _bulletSpawner;
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private float _attackRange = 6f;
    [SerializeField] private float _fireInterval = 1f;

    [Header("탄환")]
    // 가수 x 10^지수. 기본값은 20
    [SerializeField] private IncrementalNumber _damage = new IncrementalNumber(2, 1);
    // 발사한 탄환이 사라지기까지의 시간(초). 관통 탄환은 이 시간이 지나야 사라진다.
    [SerializeField] private float _bulletLifeTime = 2f;

    private readonly Collider[] _detectedEnemies = new Collider[MAX_DETECT_COUNT];
    private float _fireTimer;

    // 현재 조준 중인 적. 없으면 null
    public Collider CurrentTarget { get; private set; }

    private void Update()
    {
        FindNearestEnemy();
        UpdateFireTimer();
        TryFire();
    }

    private void UpdateFireTimer()
    {
        // 발사 간격까지만 시간을 쌓아 두어, 타겟이 없다가 생기면 바로 발사한다.
        if (_fireTimer < _fireInterval)
        {
            _fireTimer += Time.deltaTime;
        }
    }

    // 타겟이 있고 발사 간격이 찼을 때만 발사하고 타이머를 초기화한다.
    private void TryFire()
    {
        if (CurrentTarget == null || _fireTimer < _fireInterval)
        {
            return;
        }

        Fire();
        _fireTimer = 0f;
    }

    private void FindNearestEnemy()
    {
        int detectedCount = Physics.OverlapSphereNonAlloc(transform.position, _attackRange, _detectedEnemies, _enemyLayer);

        Collider nearestEnemy = null;
        float nearestSqrDistance = float.MaxValue;

        for (int i = 0; i < detectedCount; i++)
        {
            // 거리 비교만 하므로 제곱근 계산이 없는 sqrMagnitude를 사용한다.
            float sqrDistance = (_detectedEnemies[i].transform.position - transform.position).sqrMagnitude;
            if (sqrDistance < nearestSqrDistance)
            {
                nearestSqrDistance = sqrDistance;
                nearestEnemy = _detectedEnemies[i];
            }
        }

        CurrentTarget = nearestEnemy;
    }

    private void Fire()
    {
        Vector3 targetCenter = CurrentTarget.bounds.center;
        Vector3 startPosition = _playerWeapon.MuzzlePoint.position;

        // 타겟 몸통 높이에서 출발시켜 수평 비행하게 한다.
        // 빗나가도 바닥 밑으로 내려가지 않아 만료 이펙트가 보이고, 관통 탄환은 뒤의 적까지 맞힐 수 있다.
        startPosition.y = targetCenter.y;

        // 방향은 발사 시점에 한 번만 정하고, 탄환은 그 방향으로 직선 이동한다.
        Vector3 direction = (targetCenter - startPosition).normalized;

        _bulletSpawner.Fire(startPosition, direction, _damage, _playerWeapon.IsPiercing, _bulletLifeTime,
            _playerWeapon.WeaponData);
    }
}
