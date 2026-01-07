using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionCameraFollow : MonoBehaviour
{
    [Header("Target & Follow")]
    public Transform target;
    public float cameraHeight = 1.5f;
    public Vector3 offset = new Vector3(0, 0, -6);

    [Header("Rotation Settings")]
    public float mouseSensitivity = 1.2f;
    public float minPitch = -20f;
    public float maxPitch = 35f;

    [Header("Smooth Settings")]
    public float positionSmooth = 2.5f;
    public float rotationSmooth = 8f;

    private float yaw;
    private float pitch;

    void Start()
    {
        // 初始化鼠标锁定和初始角度
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    void LateUpdate()
    {
        if (!target) return;

        // 1) 读鼠标输入
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // 2) 计算旋转
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        // 3) 构造 pivot（观察高度中心）
        Vector3 pivot = target.position + Vector3.up * cameraHeight;

        // 4) 计算期望位置
        Vector3 desiredPos = pivot + rotation * offset;

        // 5) 平滑跟随位置
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            positionSmooth * Time.deltaTime
        );

        // 6) 平滑跟随旋转
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotation,
            rotationSmooth * Time.deltaTime
        );
    }
}
