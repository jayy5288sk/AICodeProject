using System;
using UnityEngine;

// 발사 시 정해진 방향으로 직선 비행하는 탄환. 적에게 닿으면 데미지를 준다.
// 비관통 탄환은 첫 적에게 닿으면 풀로 돌아가고, 관통 탄환은 계속 날아가 뒤에 있는 적도 맞힌다.
// 모양과 이펙트는 발사한 무기의 WeaponData를 따른다.
// 명중하면 적 몸통에 피격 이펙트를, 수명이 끝나면 마지막 위치에 만료 이펙트를 재생한다.
public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _moveSpeed = 8f;
    [SerializeField] private int _damage = 20;
    // 발사 후 풀로 돌아가기까지의 시간(초). 관통 탄환은 이 시간이 지나야 사라진다.
    [SerializeField] private float _lifeTime = 2f;
    // 카메라 각도에 맞춰 스프라이트를 눕히는 기울기
    [SerializeField] private float _tiltAngle = 45f;

    private WeaponData _weaponData;
    private Vector3 _moveDirection;
    private bool _isPiercing;
    private float _elapsedTime;
    private float _animationTime;
    private bool _isReleased;
    private Action<Bullet> _releaseToPool;
    private SpriteEffectSpawner _spriteEffectSpawner;

    // 풀에서 처음 생성될 때 한 번만 호출한다.
    public void Initialize(Action<Bullet> releaseToPool, SpriteEffectSpawner spriteEffectSpawner)
    {
        _releaseToPool = releaseToPool;
        _spriteEffectSpawner = spriteEffectSpawner;
    }

    public void Launch(Vector3 startPosition, Vector3 direction, bool isPiercing, WeaponData weaponData)
    {
        transform.position = startPosition;
        _rigidbody.position = startPosition;
        _moveDirection = direction;
        _isPiercing = isPiercing;
        _weaponData = weaponData;
        _elapsedTime = 0f;
        _animationTime = 0f;
        _isReleased = false;

        _spriteRenderer.sprite = _weaponData.FlightFrames[0];
        RotateSprite(direction);
    }

    private void Update()
    {
        UpdateFlightFrame();
    }

    private void FixedUpdate()
    {
        if (TryExpire())
        {
            return;
        }

        MoveStraight();
    }

    // 스프라이트의 오른쪽(탄두)이 진행 방향을 향하도록 돌린다.
    private void RotateSprite(Vector3 direction)
    {
        float angle = Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg;
        _spriteRenderer.transform.localRotation = Quaternion.Euler(_tiltAngle, 0f, angle);
        // 왼쪽으로 날아갈 때 위아래가 뒤집혀 보이지 않게 한다.
        _spriteRenderer.flipY = direction.x < 0f;
    }

    // 비행 프레임을 순서대로 한 번 재생하고 마지막 프레임을 유지한다.
    private void UpdateFlightFrame()
    {
        _animationTime += Time.deltaTime;
        Sprite[] frames = _weaponData.FlightFrames;
        int frameIndex = Mathf.Min((int)(_animationTime * _weaponData.FlightFrameRate), frames.Length - 1);
        _spriteRenderer.sprite = frames[frameIndex];
    }

    // 수명을 누적하고, 만료되었으면 만료 이펙트를 재생하고 풀로 돌아간 뒤 true를 반환한다.
    private bool TryExpire()
    {
        _elapsedTime += Time.fixedDeltaTime;

        // 타겟의 생존 여부와 관계없이 수명이 지나면 풀로 돌아간다.
        if (_elapsedTime >= _lifeTime)
        {
            _spriteEffectSpawner.Spawn(_weaponData.ExpireFrames, _weaponData.EffectFrameRate, _rigidbody.position);
            ReleaseToPool();
            return true;
        }

        return false;
    }

    // 발사 시 저장한 방향으로만 이동한다. (타겟을 따라가지 않음)
    private void MoveStraight()
    {
        _rigidbody.MovePosition(_rigidbody.position + _moveDirection * (_moveSpeed * Time.fixedDeltaTime));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out EnemyHealth enemyHealth))
        {
            return;
        }

        // 이미 풀로 돌아간 탄환은 같은 물리 프레임에 다른 적과 닿아도 처리하지 않는다.
        if (_isReleased)
        {
            return;
        }

        // 적이 죽어 비활성화되면 콜라이더 위치를 읽을 수 없으므로, 데미지를 주기 전에 저장한다.
        Vector3 hitPosition = other.bounds.center;
        enemyHealth.TakeDamage(_damage);
        // 적 콜라이더 중심(몸통)에 피격 이펙트를 재생한다.
        _spriteEffectSpawner.Spawn(_weaponData.HitFrames, _weaponData.EffectFrameRate, hitPosition);

        // 관통 탄환은 풀로 돌아가지 않고 계속 날아간다.
        if (_isPiercing)
        {
            return;
        }

        ReleaseToPool();
    }

    private void ReleaseToPool()
    {
        // 같은 프레임에 명중과 수명 만료가 겹쳐도 풀에 두 번 반환되지 않도록 막는다.
        if (_isReleased)
        {
            return;
        }

        _isReleased = true;
        _releaseToPool(this);
    }
}
