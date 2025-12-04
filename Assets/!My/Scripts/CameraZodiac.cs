using System;
using UnityEngine;
using DG.Tweening;
using Unity.Cinemachine;
using System.Collections.Generic;
using System.Collections;

public class CameraZodiac : MonoBehaviour
{
    [SerializeField] private Transform lookAt;
    [SerializeField] private float durationRotation = 2f;
    [SerializeField] private float durationZoom = 3f;
    [SerializeField] private Vector2 zoomSettings = new Vector2(50f, 70f);

    private CinemachineCamera cinemachineCamera;

    private bool isZoom;

    private void Awake()
    {
        cinemachineCamera = GetComponent<CinemachineCamera>();
    }

    public IEnumerator CameraLookPoint(Vector3 position, bool isZoom)
    {
        if (isZoom != this.isZoom)
            StartCoroutine(MoveZoom(isZoom));

        yield return lookAt.DOMove(position, durationRotation).WaitForCompletion();
    }

    private IEnumerator MoveZoom(bool isZoom)
    {
        yield return DOVirtual.Float(cinemachineCamera.Lens.FieldOfView, isZoom ? zoomSettings.x : zoomSettings.y, durationZoom,
            (fov) => cinemachineCamera.Lens.FieldOfView = fov).WaitForCompletion();
    }
}
