
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class cat_controller : MonoBehaviour
{
    public float speed = 5f;

    void Start()
    {
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            transform.Translate(-speed * Time.deltaTime, 0, 0);
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.Translate(speed * Time.deltaTime, 0, 0);
        }
    }
}
