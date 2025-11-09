using System;
using UnityEngine;

namespace FoxRunner
{
    public class PlayerController : MonoBehaviour
    {
        private CharacterController _characterController;
        private Vector3 _direction;

        public float gravity = 9.81f * 2f;
        public float jumpForce = 8f;

        void Awake()
        {
            _characterController = GetComponent<CharacterController>();
        }

        void OnEnable()
        {
            _direction = Vector3.zero;
        }

        void Update()
        {
            if (_characterController.isGrounded)
            {
                _direction = Vector3.down;

                if (Input.GetButton("Jump"))
                {
                    _direction = Vector3.up * jumpForce;
                }
            }
            else
            {
                _direction += Vector3.down * (gravity * Time.deltaTime);
            }

            _characterController.Move(_direction * Time.deltaTime);
        }
    }
}