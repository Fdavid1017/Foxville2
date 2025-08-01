using System;
using UnityEngine;

public static class StringExtensions
{
    public static KeyCode ToKeyCode(this string letter)
    {
        return (KeyCode)Enum.Parse(typeof(KeyCode), letter.ToUpper());
    }
}