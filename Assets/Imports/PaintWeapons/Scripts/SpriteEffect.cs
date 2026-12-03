using System;
using UnityEngine;

// 받은 프레임을 순서대로 한 번 재생한 뒤 풀로 돌아가는 스프라이트 이펙트.
public class SpriteEffect : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private Sprite[] _frames;
    private float _frameRate;
    private float _elapsedTime;
    private Action<SpriteEffect> _releaseToPool;

    // 풀에서 처음 생성될 때 한 번만 호출한다.
    public void Initialize(Action<SpriteEffect> releaseToPool)
    {
        _releaseToPool = releaseToPool;
    }

    public void Play(Sprite[] frames, float frameRate, Vector3 position)
    {
        transform.position = position;
        _frames = frames;
        _frameRate = frameRate;
        _elapsedTime = 0f;
        _spriteRenderer.sprite = _frames[0];
    }

    private void Update()
    {
        UpdateFrame();
    }

    // 경과 시간에 맞는 프레임을 보여 주고, 마지막 프레임까지 끝나면 풀로 돌아간다.
    private void UpdateFrame()
    {
        _elapsedTime += Time.deltaTime;
        int frameIndex = (int)(_elapsedTime * _frameRate);

        if (frameIndex >= _frames.Length)
        {
            _releaseToPool(this);
            return;
        }

        _spriteRenderer.sprite = _frames[frameIndex];
    }
}
