using UnityEngine;
using UnityEngine.Pool;

// 스프라이트 이펙트를 ObjectPool로 재사용해 원하는 위치에서 재생해 준다.
public class SpriteEffectSpawner : MonoBehaviour
{
    [SerializeField] private SpriteEffect _spriteEffectPrefab;
    // 이펙트가 적 스프라이트에 가려지지 않도록 카메라 쪽으로 당길 때 기준이 된다.
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _cameraOffset = 0.5f;

    [Header("이펙트 풀")]
    [SerializeField] private int _poolDefaultCapacity = 10;
    [SerializeField] private int _poolMaxSize = 20;

    private ObjectPool<SpriteEffect> _spriteEffectPool;

    private void Awake()
    {
        _spriteEffectPool = new ObjectPool<SpriteEffect>(CreateSpriteEffect, OnGetSpriteEffect, OnReleaseSpriteEffect, OnDestroySpriteEffect,
            true, _poolDefaultCapacity, _poolMaxSize);
    }

    public void Spawn(Sprite[] frames, float frameRate, Vector3 position)
    {
        SpriteEffect spriteEffect = _spriteEffectPool.Get();
        spriteEffect.Play(frames, frameRate, position - _cameraTransform.forward * _cameraOffset);
    }

    private SpriteEffect CreateSpriteEffect()
    {
        SpriteEffect spriteEffect = Instantiate(_spriteEffectPrefab);
        spriteEffect.Initialize(_spriteEffectPool.Release);
        return spriteEffect;
    }

    private void OnGetSpriteEffect(SpriteEffect spriteEffect)
    {
        spriteEffect.gameObject.SetActive(true);
    }

    private void OnReleaseSpriteEffect(SpriteEffect spriteEffect)
    {
        spriteEffect.gameObject.SetActive(false);
    }

    private void OnDestroySpriteEffect(SpriteEffect spriteEffect)
    {
        Destroy(spriteEffect.gameObject);
    }
}
