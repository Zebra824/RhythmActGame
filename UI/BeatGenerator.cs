using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BeatGenerator : PanelBase
{
    public float bpm;
    public float radius;
    public Transform center;
    public int circlePerBeat;
    public Transform circle;
    public Transform point1;
    public Transform effectRing;
    public GameObject wisePoint;
    public GameObject tempPoint;
    
    private float angle;
    private float angularSpeed;
    private bool isMusicStart = false;
    private Image circleImage;
	private float playerInputTime;
    private float musicStartTime;
    private float secondsPerBeat;
    private int _beatsCount;

    private void Awake()
    {
        EventManager.Instance.AddListener<AkCallbackInfo>(EventType.MusicStart, StartMusic);
        EventManager.Instance.AddListener(EventType.BeatStart, BeatStart);
        EventManager.Instance.AddListener(EventType.PlayerAttack, OnPlayerAttack);
        //circleImage = circle.GetComponent<Image>();
    }

    private void Start()
    {
        secondsPerBeat = 60f / bpm;
        float circleTime = circlePerBeat * secondsPerBeat;
        angularSpeed = (2f * Mathf.PI) / circleTime;
        circle.position = center.position + new Vector3(0, radius, 0);
        //point1.position = center.position + new Vector3(0, radius, 0);
    }

    private void Update()
    {
        if (isMusicStart)
        {
            angle -= angularSpeed * Time.deltaTime;
            if (angle <= -2f * Mathf.PI)
            {
                angle += 2f * Mathf.PI;
                //StartCoroutine(FlashEffect());
                //tempPoint.SetActive(!tempPoint.activeSelf);
            }

            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius;
            circle.position = center.position + offset; 
        }
    }

    private void OnDisable()
    {
        EventManager.Instance.RemoveListener<AkCallbackInfo>(EventType.MusicStart, StartMusic);
        EventManager.Instance.RemoveListener(EventType.BeatStart,  BeatStart);
    }

    private IEnumerator FlashEffect()
    {
        effectRing.localScale = new Vector3(1.5f, 1.5f, 1.5f);
        yield return new WaitForSeconds(0.2f); 
        effectRing.localScale = Vector3.one;    
    }
    
    private void StartMusic(AkCallbackInfo info)
    {
        isMusicStart = true;
        musicStartTime = Time.time;
    }

    private void BeatStart()
    {
        //StartCoroutine(Beat());
        // _beatsCount++;
        // wisePoint.SetActive(!wisePoint.activeSelf);
    }

    private IEnumerator Beat()
    {
        wisePoint.SetActive(true);
        yield return new WaitForSeconds(0.2f); 
        wisePoint.SetActive(false);
    }

    private void OnPlayerAttack()
    {
		// playerInputTime = Time.time -  musicStartTime;
  //       float error = playerInputTime % secondsPerBeat;
  //       const float deviation = 0.1f;
  //       bool match = (error + deviation >= secondsPerBeat) || (error - deviation <= 0);
  //       StartCoroutine(CircleFlash(match));
    }

    private IEnumerator CircleFlash(bool match)
    {
        circleImage.color = match ? Color.white : Color.red;
        yield return new WaitForSeconds(0.2f);
        circleImage.color = Color.black;
    }
}
