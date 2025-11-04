using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HeroMover : MonoBehaviour
{
    [SerializeField] private CollisionDetector _detector;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private HeroAnimator _animator;
    [SerializeField] private Rotator _rotator;
    [SerializeField] private float _runSpeed;
    [SerializeField] private float _jumpHeight;

    private Rigidbody2D _rigidbody;
    private Vector2 _direction;

    private void OnEnable()
    {
        _inputReader.LeftRunKeyPressed += Run;
        _inputReader.RightRunKeyPressed += Run;
        _inputReader.JumpKeyPressed += Jump;
    }

    private void OnDisable()
    {
        _inputReader.LeftRunKeyPressed -= Run;
        _inputReader.RightRunKeyPressed -= Run;
        _inputReader.JumpKeyPressed -= Jump;
    }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _rigidbody.useAutoMass = true;
        _rigidbody.freezeRotation = true;
        _direction = Vector2.right;
    }

    private void Run(float rotateAngle)
    {
        _animator.LaunchRunAnimation();
        _rotator.Rotate(rotateAngle);
        transform.Translate(_runSpeed * _direction * Time.deltaTime);
    }

    private void Jump()
    {
        if (_detector.IsGround)
        {
            _animator.LaunchJumpAnimation();
            transform.position = new Vector2(transform.position.x, transform.position.y + _jumpHeight);
        }
    }
}