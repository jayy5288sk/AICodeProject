using System;
using UnityEngine;

// 적의 체력을 관리하고, 피격 시 체력 변경을 알리며, 체력이 0 이하가 되면 비활성화한다.
public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int _maxHealth = 100;

    private int _currentHealth;

    // 남은 체력 비율(0 ~ 1)을 전달한다.
    public event Action<float> OnHealthChanged;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(IncrementalNumber damage)
    {
        // 이 프로젝트의 체력은 int이므로 가수 x 10^지수 값으로 바꾸고, 최대 체력을 넘는 값은 잘라 낸다.
        double damageValue = damage.Coefficient * Math.Pow(10, damage.Exponent);
        int damageAmount = (int)Math.Round(Math.Min(damageValue, _maxHealth));

        _currentHealth = Mathf.Max(_currentHealth - damageAmount, 0);
        OnHealthChanged?.Invoke((float)_currentHealth / _maxHealth);

        if (_currentHealth == 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // 비활성화된 적은 타겟 탐색(OverlapSphere)에서 자동으로 제외된다.
        gameObject.SetActive(false);
    }
}
