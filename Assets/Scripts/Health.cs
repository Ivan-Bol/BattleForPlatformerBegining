using UnityEngine;
using System;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private int _maxHealth;

    private int _currentHealth;
    private bool _isDie;

    public event Action PersonHited;
    public event Action PersonDied;

    private void Start()
    {
        _currentHealth = _maxHealth;
        _isDie = false;
    }

    public void TakeDamage(int damage)
    {
        if (_isDie == false)
        {
            if (_currentHealth > damage)
            {
                _currentHealth -= damage;
                PersonHited?.Invoke();
            }
            else
            {
                _currentHealth = 0;
                PersonDied?.Invoke();
            }
        }
    }

    public void Heal(int healCount)
    {
        if (_currentHealth + healCount > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
        else
        {
            _currentHealth += healCount;
        }
    }
}