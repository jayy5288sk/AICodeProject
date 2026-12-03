# PaintWeapons

무기 4종의 외형, 탄환, 피격 이펙트, 만료 이펙트 모음.

## 필요한 것
- URP
- `IncrementalNumber`, `IDamageable.TakeDamage(IncrementalNumber)` (이 폴더에 포함하지 않음. mp15-ShotTailedTit에는 이미 있음)
- 맞는 대상: 콜라이더 + `IDamageable` 구현

## 가져가기
- Unity 에디터를 닫지 않아도 된다. `PaintWeapons` 폴더와 `PaintWeapons.meta`를 대상의 `Assets/Imports/`에 함께 복사한다.
- `.meta`를 빼면 프리팹과 데이터의 참조가 끊어진다.

## 씬 설정
1. 빈 오브젝트에 `SpriteEffectSpawner`를 붙이고 `PFB_SpriteEffect`, 카메라를 연결한다.
2. 빈 오브젝트에 `BulletSpawner`를 붙이고 `PFB_Bullet`, 위의 `SpriteEffectSpawner`, 카메라를 연결한다.
3. `PFB_Bullet`의 `Target Layer Mask`를 대상 프로젝트의 적 레이어로 다시 지정한다. (레이어 번호는 프로젝트마다 다르다)
4. `PFB_Bullet`의 `Move Speed`를 정한다. (현재 8, 기존 `BulletController`는 15)
5. `PFB_SpriteEffect`의 X 회전(현재 45)을 카메라의 X 회전과 맞춘다. 탄환은 카메라 각도를 자동으로 따른다.

## 무기 데이터 연결
| WeaponData | 무기 ID | WeaponStats |
|---|---|---|
| `DATA_Weapon_SMG` | 1 | `SMGStats` |
| `DATA_Weapon_SG` | 2 | `ShotGunStats` |
| `DATA_Weapon_AR` | 3 | `AssultRifleStats` |
| `DATA_Weapon_SR` | 4 | `SniperRifleStats` |

- `RocketLauncherStats`(ID 5)용 리소스는 없다.
- 무기 그림은 각 `WeaponStats`의 `Weapon Sprite`에 `Sprites/`의 무기 PNG를 지정한다.
- `WeaponData`는 `WeaponStats.Id`와 `WeaponData.WeaponId`가 같은 것을 고른다.

## `WeaponAction`에서 발사하기
`BulletController`를 `Instantiate`하던 부분을 `BulletSpawner.Fire` 호출로 바꾼다.

```csharp
[SerializeField] private BulletSpawner _bulletSpawner;
[SerializeField] private WeaponData[] _weaponDatas;

// Fire() 안에서. weaponData는 장착한 WeaponStats.Id로 _weaponDatas에서 고른 것
_bulletSpawner.Fire(_muzzlePoint.position, _fireDirection, _weaponSpecs.AttackPower,
    _weaponSpecs.IsPenentration, _weaponSpecs.BulletRemainTime, weaponData);
```

- `WeaponSpecsReceiver`는 현재 장착한 ID를 밖에 알려 주지 않으므로, ID를 읽을 방법을 추가해야 한다.
- `_fireDirection`은 길이가 1이어야 한다.
- `BulletRemainTime`이 0이면 탄환이 바로 사라진다. 시트 데이터가 적용됐는지 확인한다.
- 수명과 풀 반환은 `Bullet`이 맡으므로 `Destroy`를 호출하지 않는다.
- 맞는 `WeaponData`가 없는 무기(ID 5)는 `Fire`를 호출하면 안 된다. `null`을 넘기면 오류가 난다. 건너뛸지 기존 방식으로 쏠지 정한다.
- 교체하면 `WeaponAction`의 `bulletPrefab` 필드와 `Fire()`의 `rot`는 쓰이지 않으므로 정리한다.
- `_fireDirection`에는 높이(y) 성분이 있어 탄환이 아래로 기울 수 있다. 그러면 관통 탄환이 뒤의 적을 놓치거나 만료 이펙트가 바닥에 가릴 수 있다. 수평 발사를 원하면 시작 위치의 y를 타겟 중심 높이로 맞춘 뒤 방향을 계산한다.

## 참고
- 총구는 무기 스프라이트의 오른쪽 끝 중앙을 기준으로 그렸다.
- 크기는 각 PNG의 Pixels Per Unit으로 조절한다. (무기 330, 탄환 200, 이펙트 170)
