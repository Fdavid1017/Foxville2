using System;
using UnityEngine;

namespace FoxRunner
{
    public class PlayerController : MonoBehaviour
    {
        static readonly int Jump = Animator.StringToHash("Jump");
        static readonly int Idle = Animator.StringToHash("Idle");
        static readonly int Sleep = Animator.StringToHash("Sleep");
        static readonly int LookAround = Animator.StringToHash("LookAround");

        private CharacterController _characterController;
        private Vector3 _direction;
        private Animator _animator;


        public float gravity = 9.81f * 2f;
        public float jumpForce = 8f;

        void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _animator = GetComponent<Animator>();
        }

        void OnEnable()
        {
            _direction = Vector3.zero;
            switch (UnityEngine.Random.Range(0, 1))
            {
                case 1:
                    _animator.SetTrigger(Sleep);
                    break;
                case 0:
                default:
                    _animator.SetTrigger(Idle);
                    LookAroundTrigger();
                    break;
            }
        }

        void FixedUpdate()
        {
            if (_characterController.isGrounded)
            {
                _direction = Vector3.down;

                if (Input.GetButton("Jump") || Input.GetKey(KeyCode.W))
                {
                    _direction = Vector3.up * jumpForce;
                    _animator.SetTrigger(Jump);

                    if (GameManager.Instance.GameSpeed == 0)
                    {
                        GameManager.Instance.StartGame();
                    }
                }
            }
            else
            {
                _direction += Vector3.down * (gravity * Time.deltaTime);
            }

            _characterController.Move(_direction * Time.deltaTime);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Obstacle"))
            {
                GameManager.Instance.GameOver();
            }
        }

        void InvokeLookAround()
        {
            Invoke(nameof(LookAroundTrigger), UnityEngine.Random.Range(5f, 15f));
        }

        void LookAroundTrigger()
        {
            var animatorInfo = _animator.GetCurrentAnimatorClipInfo(0);
            var currentAnimation = animatorInfo[0].clip.GetHashCode();

            if (currentAnimation == Idle)
            {
                _animator.SetTrigger(LookAround);
                InvokeLookAround();
            }
        }
    }
}