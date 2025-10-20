using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputDevice
{
    public static Keyboard keyboard;
    public static Mouse mouse;

    static PlayerInputDevice()
    {
        keyboard = Keyboard.current;
        mouse = Mouse.current;
    }

    public static Vector2 GetMoveInput()
    {
        Vector2 move = Vector2.zero;
        float A = -keyboard.aKey.ReadValue();
        float D = keyboard.dKey.ReadValue();
        float W = keyboard.wKey.ReadValue();
        float S = -keyboard.sKey.ReadValue();
        move.x = A + D;
        move.y = W + S;
        return move;
    }

    public static bool GetIsJump()
    {
        bool jump = false;
        if (keyboard.kKey.isPressed)
            jump = true;
        return jump;
    }

    public static bool GetIsAttack()
    {
        bool attack = false;
        if (keyboard.jKey.isPressed)
            attack = true;
        return attack;
    }
}
