using UnityEngine;

public class Kit : Item
{
    [SerializeField] private int _healingCount;

    public int HealingCount => _healingCount;
}