using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ParryPlayer : MonoBehaviour
{
    [Header("左右移動の速度と範囲")]
    [SerializeField, Min(0)] private float moveSpeed = 4f;
    [SerializeField] private float leftLimit = -5.5f;
    [SerializeField] private float rightLimit = 0f;

    [Header("スペースを押したときの発光")]
    [SerializeField, Min(.01f)] private float flashDuration = .16f;
    [SerializeField] private Shader flashShader;

    private SpriteRenderer visual;
    private Material original, flash;
    private float remaining;

    private void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        original = visual.sharedMaterial;
        if (flashShader) flash = new Material(flashShader);
    }

    private void Update()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Time.deltaTime <= 0) return;
        int direction = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x + direction * moveSpeed * Time.deltaTime, leftLimit, rightLimit);
        transform.position = position;

        // 成功判定は敵側で行い、入力の合図は空振りでも表示する。
        remaining = Mathf.Max(0, remaining - Time.deltaTime);
        if (flash && Input.GetKeyDown(KeyCode.Space))
        {
            remaining = flashDuration;
            visual.sharedMaterial = flash;
        }
        if (remaining > 0) flash.SetFloat("_Flash", remaining / flashDuration);
        else if (flash && visual.sharedMaterial == flash) visual.sharedMaterial = original;
#endif
    }

    private void OnDisable()
    {
        remaining = 0;
        if (visual && flash && visual.sharedMaterial == flash) visual.sharedMaterial = original;
    }

    private void OnDestroy()
    {
        if (flash) Destroy(flash);
    }
}
