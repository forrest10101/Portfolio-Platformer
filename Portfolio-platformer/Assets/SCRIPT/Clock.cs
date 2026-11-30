using UnityEngine;
using TMPro;
using System;

public class Clock : MonoBehaviour
{
    [SerializeField] private TMP_Text clockText;

    private void Update()
    {
        clockText.text = DateTime.Now.ToString("HH:mm");
    }
}