using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraShake : MonoBehaviour
{
    private CinemachineVirtualCamera cinemachineVirtualCamera;
    [SerializeField] float shakeIntensity = 1.0f;
    [SerializeField] float shakeTime = 0.2f;

    private float timer = 0;

    private CinemachineBasicMultiChannelPerlin _cbmcp;
    private void Awake()
    {
        cinemachineVirtualCamera = GetComponent<CinemachineVirtualCamera>();
    }

    private void Start()
    {
        StopShake();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ShakeCameraCheat()
    {
        StartCoroutine(ShakeCamera());
    }

    public IEnumerator  ShakeCamera()
    {
        CinemachineBasicMultiChannelPerlin _cbmcp = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        _cbmcp.m_AmplitudeGain= shakeIntensity;

        timer = shakeTime;
        float auxTimer = 0f;
        while(auxTimer< timer)
        {
            auxTimer += Time.deltaTime;
            yield return null;
        }
        StopShake();
    }

    void StopShake()
    {
        CinemachineBasicMultiChannelPerlin _cbmcp = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        _cbmcp.m_AmplitudeGain = 0;
        timer = 0;
    }
}
