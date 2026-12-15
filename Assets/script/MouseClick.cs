
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections;

public class MouseClick : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("拡大率")]
    [SerializeField] private float hoverScale = 1.1f;

    [Header("変化の速さ")]
    [SerializeField] private float speed = 10f;

    // 画像をInspectorから設定する
    public Image normalImage;
    public GameObject brokenImage;

    private RectTransform rectTransform;
    private Vector3 normalScale;
    private Vector3 targetScale;

    void Start()
    {
        targetScale = normalScale;

        // 最初は通常画像を表示
        normalImage.enabled = true;
        brokenImage.SetActive(false);
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        normalScale = rectTransform.localScale;
        targetScale = normalScale;
    }

    private void Update()
    {
        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            targetScale,
            Time.unscaledDeltaTime * speed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = normalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = normalScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // 通常画像を消す
        normalImage.enabled = false;

        // 割れた画像を表示
        brokenImage.SetActive(true);

        // クリック時次のシーンに飛ぶ 
        StartCoroutine(LoadNextScene());
    }

    // シーン切り替え処理
    private IEnumerator LoadNextScene()
    {
        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("GameScene");
    }
}