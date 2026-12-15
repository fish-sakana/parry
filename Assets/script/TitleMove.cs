
using UnityEngine;

public class TitleMove : MonoBehaviour
{
    [Header("移動の強さ")]
    [SerializeField] private float strength = 0.2f;

    [Header("追従の速さ")]
    [SerializeField] private float smoothSpeed = 5f;

    private Vector3 startPosition;
    private Camera mainCamera;

    private void Start()
    {
        // 最初に配置した位置を保存する
        startPosition = transform.position;

        // メインカメラを取得する
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (mainCamera == null)
            return;

        // マウスの画面上の位置を取得する
        Vector3 mouse = Input.mousePosition;

        // 画面上の位置を0～1の範囲に変換する
        Vector3 mousePosition = mainCamera.ScreenToViewportPoint(mouse);

        // 画面の中央を基準にする
        float mouseX = mousePosition.x - 0.5f;
        float mouseY = mousePosition.y - 0.5f;

        // カメラの向きに合わせて移動量を計算する
        Vector3 offset = mainCamera.transform.right * mouseX * strength + mainCamera.transform.up * mouseY * strength;

        // マウスと反対方向に少し動かす
        Vector3 targetPosition = startPosition - offset;

        // なめらかに移動する
        transform.position = Vector3.Lerp(transform.position,targetPosition,Time.deltaTime * smoothSpeed);
    }
}
