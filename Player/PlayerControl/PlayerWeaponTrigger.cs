using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeaponTrigger : MonoBehaviour
{
    public PlayerController controller;
    private Collider2D _weaponCollider;

    public CameraControl camera;
    // Start is called before the first frame update
    void Start()
    {
        _weaponCollider = GetComponent<Collider2D>();
        camera = FindObjectOfType<CameraControl>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyWeaponTrigger"))
        {
            controller.IsInvincible = true;
            AkUnitySoundEngine.PostEvent("Play_Sword", gameObject);
            controller.Data.CurAttackCount++;
            camera.shakePlayer.PlayFeedbacks();
            //controller.FramePause.TimePause(1f);
        }

        if (collision.CompareTag("EnemyCollider"))
        {
            collision.GetComponent<DemoBossController>().Hurt(controller.transform.position);
        }
        
    }
}
