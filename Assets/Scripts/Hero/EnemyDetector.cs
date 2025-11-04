using UnityEngine;

public class EnemyDetector : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Attacker _attacker;
    [SerializeField] private float _foundRadius;

    private void OnEnable()
    {
        _inputReader.AttackKeyPressed += TryDetect;
    }

    private void OnDisable()
    {
        _inputReader.AttackKeyPressed -= TryDetect;
    }

    private void TryDetect()
    {
        Collider2D collider = Physics2D.OverlapCircle(transform.position, _foundRadius);

        if (collider.gameObject.TryGetComponent<IDamageable>(out IDamageable health))
            _attacker.Attack(health);
    }
}