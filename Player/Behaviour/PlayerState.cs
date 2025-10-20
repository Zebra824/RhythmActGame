using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState
{
    public class PlayerStateID
    {
        public const int none = 0;
        public const int idle = 1 << 0;
        public const int move = 1 << 1;
        public const int attack = 1 << 2;
        public const int jump = 1 << 3;
        public const int dash = 1 << 4;
        public const int hurted = 1 << 5;
        public const int death = 1 << 6;
        public const int cancelJump = 1 << 7;
    }
}
