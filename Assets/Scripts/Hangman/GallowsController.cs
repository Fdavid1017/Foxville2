using System;
using UnityEngine;

namespace Hangman
{
    public class GallowsController : MonoBehaviour
    {
        static readonly int RopeAdded = Animator.StringToHash("RopeAdded");
        static readonly int LoopAdded = Animator.StringToHash("LoopAdded");
        static readonly int HeadAdded = Animator.StringToHash("HeadAdded");
        static readonly int BodyAdded = Animator.StringToHash("BodyAdded");
        static readonly int LeftArmAdded = Animator.StringToHash("LeftArmAdded");
        static readonly int RightArmAdded = Animator.StringToHash("RightArmAdded");
        static readonly int LeftLegAdded = Animator.StringToHash("LeftLegAdded");
        static readonly int RightLegAdded = Animator.StringToHash("RightLegAdded");

        private Animator animator;

        #region Hangman Parts

        [Header("Hangman parts")]
        public GameObject top;

        public GameObject rope;
        public GameObject loop;
        public GameObject head;
        public GameObject headDead;
        public GameObject body;
        public GameObject leftArm;
        public GameObject rightArm;
        public GameObject leftLeg;
        public GameObject rightLeg;

        #endregion

        void Start()
        {
            animator = GetComponent<Animator>();
            ResetGallows();
        }

        public void ResetGallows()
        {
            var parts = new GameObject[]
            {
                top, rope, loop, head, headDead, body, leftArm, rightArm, leftLeg, rightLeg
            };

            foreach (var part in parts)
            {
                part.SetActive(false);
            }
        }

        public void OnWrongLetterChosen(byte wrongCount)
        {
            switch (wrongCount)
            {
                case 1:
                    top.SetActive(true);
                    break;
                case 2:
                    rope.SetActive(true);
                    animator.SetTrigger(RopeAdded);
                    break;
                case 3:
                    loop.SetActive(true);
                    animator.SetTrigger(LoopAdded);
                    break;
                case 4:
                    head.SetActive(true);
                    animator.SetTrigger(HeadAdded);
                    break;
                case 5:
                    body.SetActive(true);
                    animator.SetTrigger(BodyAdded);
                    break;
                case 6:
                    leftArm.SetActive(true);
                    animator.SetTrigger(LeftArmAdded);
                    break;
                case 7:
                    rightArm.SetActive(true);
                    animator.SetTrigger(RightArmAdded);
                    break;
                case 8:
                    leftLeg.SetActive(true);
                    animator.SetTrigger(LeftLegAdded);
                    break;
                case 9:
                    rightLeg.SetActive(true);
                    headDead.SetActive(true);
                    animator.SetTrigger(RightLegAdded);
                    break;
                default:
                    throw new Exception("Invalid wrong letter count: " + wrongCount);
            }
        }
    }
}