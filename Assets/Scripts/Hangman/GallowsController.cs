using System;
using UnityEngine;

namespace Hangman
{
    public class GallowsController : MonoBehaviour
    {
        public void OnWrongLetterChosen(byte wrongCount)
        {
            Debug.Log("Wrong letter count: " + wrongCount);
        }
    }
}