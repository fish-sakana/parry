using UnityEngine;
using UnityEngine.Events;

public class EnemyFSM : MonoBehaviour
{
    public enum EnemyState { Idle, Telegraph, Attack, Stun, Cooldown, Die }

    [Header("対象と攻撃範囲（XY平面）")]
    [SerializeField] private Transform player;
    [SerializeField, Min(0)] private float attackRange = 7f;
    [SerializeField] private bool spaceParry;

    [Header("各状態の秒数")]
    [SerializeField, Min(0)] private float idleDuration = 0f;
    [SerializeField, Min(.01f)] private float telegraphDuration = .65f;
    [SerializeField, Min(.01f)] private float attackDuration = .2f;
    [SerializeField, Min(.01f)] private float stunDuration = 2f;
    [SerializeField, Min(0)] private float cooldownDuration = 1f;
    [SerializeField, Min(0)] private float warningDuration = .12f;
    [SerializeField, Min(0)] private float hitStop = .08f;

    [Header("画像（順に待機・構え・振り上げ・振り下ろし・振り抜き）")]
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private Sprite idle, ready, raised, swing, finish;
    [SerializeField] private Sprite stunned, dead;
    [SerializeField, Min(.01f)] private float attackSpriteScale = 1f;
    [SerializeField] private bool facesLeft = true;

    [Header("命中・パリィ成功時に呼ぶ処理")]
    public UnityEvent onHit = new UnityEvent();
    public UnityEvent onParried = new UnityEvent();

    public EnemyState State { get; private set; }
    private float stateTimer;
    private Vector3 baseScale;
    private Color baseColor;
    private bool facingRight;

    private bool InRange => player && player.gameObject.activeInHierarchy &&
        Vector2.Distance(transform.position, player.position) <= attackRange;

    private void Awake()
    {
        if (!visual) visual = GetComponentInChildren<SpriteRenderer>();
        if (!visual) return;
        if (!idle) idle = visual.sprite;
        baseScale = visual.transform.localScale;
        baseColor = visual.color;
    }

    private void Update()
    {
        if (Time.deltaTime <= 0) return;
        if (State == EnemyState.Die && stateTimer >= .45f) return;
        stateTimer += Time.deltaTime;

        switch (State)
        {
            case EnemyState.Idle:
                if (player) facingRight = player.position.x > transform.position.x;
                if (InRange && stateTimer >= idleDuration) ChangeState(EnemyState.Telegraph);
                break;
            case EnemyState.Telegraph:
                // 構えたら最後まで振り切る。離れた相手には当たらない。
                if (stateTimer >= telegraphDuration) ChangeState(EnemyState.Attack);
                break;
            case EnemyState.Attack:
#if ENABLE_LEGACY_INPUT_MANAGER
                if (spaceParry && Input.GetKeyDown(KeyCode.Space)) OnParried();
#endif
                // 受付の最終フレームまでパリィを優先し、命中は一度だけ通知する。
                if (State == EnemyState.Attack && stateTimer >= attackDuration)
                {
                    bool hit = InRange;
                    ChangeState(EnemyState.Cooldown);
                    if (hit) onHit.Invoke();
                }
                break;
            case EnemyState.Stun:
                if (stateTimer >= stunDuration) ChangeState(EnemyState.Idle);
                break;
            case EnemyState.Cooldown:
                if (stateTimer >= cooldownDuration) ChangeState(EnemyState.Idle);
                break;
        }
        Draw();
    }

    public void OnParried()
    {
        if (State != EnemyState.Attack || !InRange) return;
        ChangeState(EnemyState.Stun);
        onParried.Invoke();
    }

    public void Die() => ChangeState(EnemyState.Die);

    public void ChangeState(EnemyState newState)
    {
        if (State == EnemyState.Die) return;
        State = newState;
        stateTimer = 0f;
        Draw();
    }

    private void Draw()
    {
        if (!visual) return;
        Sprite frame = idle;
        Color tint = Color.white;
        float stretch = 1f;
        float width = 1f;
        switch (State)
        {
            case EnemyState.Idle:
                stretch += .015f * Mathf.Sin(stateTimer * 4f);
                break;
            case EnemyState.Telegraph:
                float t = Mathf.Clamp01(stateTimer / telegraphDuration);
                frame = t < .4f ? ready : raised;
                stretch -= .09f * t;
                tint = telegraphDuration - stateTimer <= warningDuration
                    ? Color.yellow : Color.Lerp(Color.white, new Color(1,.55f,.35f), t);
                break;
            case EnemyState.Attack:
                frame = stateTimer < attackDuration * .4f ? swing : finish;
                width = 1.1f;
                tint = new Color(1,.32f,.3f);
                break;
            case EnemyState.Stun:
                // 敵だけを一瞬静止させ、反動を徐々に弱める。
                float elapsed = Mathf.Max(0, stateTimer - hitStop);
                frame = stunned ? stunned : ready;
                tint = elapsed == 0 ? Color.cyan : new Color(.65f,.85f,1);
                stretch = .92f + .14f * Mathf.Cos(elapsed * 38) * Mathf.Exp(-elapsed * 7);
                break;
            case EnemyState.Cooldown:
                float recovery = Mathf.Clamp01(stateTimer / Mathf.Max(.01f, cooldownDuration));
                frame = recovery < .65f ? finish : ready;
                stretch = .85f + .15f * recovery;
                tint = Color.Lerp(Color.gray, Color.white, recovery);
                break;
            case EnemyState.Die:
                frame = dead ? dead : idle;
                float fade = Mathf.Clamp01(stateTimer / .45f);
                stretch -= .55f * fade;
                tint = new Color(1,1,1,1 - fade);
                break;
        }

        visual.sprite = frame ? frame : idle;
        visual.flipX = facingRight == facesLeft;
        visual.color = baseColor * tint;
        // 攻撃シートと待機画像の解像度差を補正する。
        float scale = visual.sprite == idle ? 1f : attackSpriteScale;
        visual.transform.localScale = new Vector3(baseScale.x * scale * width,
            baseScale.y * scale * stretch, baseScale.z);
    }
}
