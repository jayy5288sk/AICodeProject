// 데미지를 받을 수 있는 대상. 탄환은 이 인터페이스만 알면 되므로 적의 구현과 분리된다.
public interface IDamageable
{
    void TakeDamage(IncrementalNumber damage);
}
