using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FramePause
{
   private Animator _animator;
   private float _animatorSpeed;
   private Rigidbody2D _rigidbody;

   public FramePause(Animator animator, Rigidbody2D rigidbody)
   {
      _animator = animator;
      _animatorSpeed = _animator.speed;
      _rigidbody = rigidbody;
   }

   public void TimePause(float pauseTime)
   {
      _animator.speed = 0;
      CoroutineRunner.Instance.InitCoroutine(CancelEffect(pauseTime));
   }

   public void TimeSlow(float slowTime, float timeScale)
   {
      _animatorSpeed = _animator.speed;
      _animator.speed = slowTime;
   }

   private IEnumerator CancelEffect(float effectTime)
   {
      yield return new WaitForSecondsRealtime(effectTime);
      _animator.speed = _animatorSpeed;
   }
}