using UnityEngine;

// 무기 한 종류의 외형, 비행 탄환, 피격 이펙트, 만료 이펙트 스프라이트를 묶은 데이터.
[CreateAssetMenu(fileName = "WeaponData", menuName = "Game/Weapon Data")]
public class WeaponData : ScriptableObject
{
    // 외부 무기 스탯과 짝을 맞추는 번호 (SMG 1, SG 2, AR 3, SR 4)
    [SerializeField] private int _weaponId;
    [SerializeField] private Sprite _weaponSprite;

    [Header("탄환")]
    // 발사 후 순서대로 한 번 재생하고 마지막 프레임을 유지한다.
    [SerializeField] private Sprite[] _flightFrames;
    [SerializeField] private float _flightFrameRate = 24f;

    [Header("이펙트")]
    // 적에게 명중했을 때
    [SerializeField] private Sprite[] _hitFrames;
    // 수명이 끝나 사라질 때
    [SerializeField] private Sprite[] _expireFrames;
    [SerializeField] private float _effectFrameRate = 12f;

    public int WeaponId => _weaponId;
    public Sprite WeaponSprite => _weaponSprite;
    public Sprite[] FlightFrames => _flightFrames;
    public float FlightFrameRate => _flightFrameRate;
    public Sprite[] HitFrames => _hitFrames;
    public Sprite[] ExpireFrames => _expireFrames;
    public float EffectFrameRate => _effectFrameRate;
}
