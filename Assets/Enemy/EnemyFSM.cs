using UnityEngine;

/// <summary>
/// パリィアクション用 敵AIのミニマムFSMテンプレート
/// 状態（State）の切り替えと、各状態の経過時間管理の骨格を提供します。
/// </summary>
public class EnemyFSM : MonoBehaviour
{
    // 敵の行動状態（ステート）の定義
    public enum EnemyState
    {
        Idle,       // 待機・索敵
        Telegraph,  // 攻撃の予兆（構え・光る演出など）
        Attack,     // 攻撃判定の発生
        Stun,       // パリィされて硬直（無防備状態）
        Cooldown,    // 攻撃後の隙（パリィされなかった場合）
        Die         // 死亡状態
    }

    [Header("現在の状態（デバッグ確認用）")]
    [SerializeField] private EnemyState currentState = EnemyState.Idle;

    [Header("プランナ調整用パラメータ（秒数）")]
    [SerializeField] private float idleDuration = 1.5f;       // 次の攻撃までの待機時間
    [SerializeField] private float telegraphDuration = 0.6f;  // 予兆の長さ（パリィのタイミング計り用）
    [SerializeField] private float attackDuration = 0.2f;     // 攻撃判定が出ている時間
    [SerializeField] private float stunDuration = 2.0f;       // パリィされた後の硬直時間
    [SerializeField] private float cooldownDuration = 1.0f;   // 通常の攻撃後硬直時間

    // 現在のステートに入ってからの経過時間
    private float stateTimer = 0f;

    private void Start()
    {
        // 初期状態としてIdleへ遷移
        ChangeState(EnemyState.Idle);
    }

    private void Update()
    {
        // 経過時間をカウント
        stateTimer += Time.deltaTime;

        // 現在の状態に応じた毎フレームの更新処理
        switch (currentState)
        {
            case EnemyState.Idle:
                // 【実装ガイド】
                // ・プレイヤーの方向を向く、または間合いを詰める移動処理
                // ・一定時間（idleDuration）経過、または攻撃範囲内に入ったら Telegraph へ遷移
                //   例: if (stateTimer >= idleDuration) ChangeState(EnemyState.Telegraph);
                break;

            case EnemyState.Telegraph:
                // 【実装ガイド】
                // ・予兆の継続演出（チャージエフェクトの更新など）
                // ・予兆時間（telegraphDuration）が経過したら Attack へ遷移
                //   例: if (stateTimer >= telegraphDuration) ChangeState(EnemyState.Attack);
                break;

            case EnemyState.Attack:
                // 【実装ガイド】
                // ・攻撃判定（Hitbox）の移動や追従処理
                // ・攻撃時間（attackDuration）が経過したら（＝パリィされずに攻撃が終わったら）Cooldown へ遷移
                //   例: if (stateTimer >= attackDuration) ChangeState(EnemyState.Cooldown);
                break;

            case EnemyState.Stun:
                // 【実装ガイド】
                // ・よろけアニメーションの再生や、無防備状態の視覚演出（頭上の星など）
                // ・硬直時間（stunDuration）が経過したら体制を立て直し Idle へ遷移
                //   例: if (stateTimer >= stunDuration) ChangeState(EnemyState.Idle);
                break;

            case EnemyState.Cooldown:
                // 【実装ガイド】
                // ・攻撃後のフォロースルー（隙）の待機処理
                // ・硬直時間（cooldownDuration）が経過したら Idle へ遷移
                //   例: if (stateTimer >= cooldownDuration) ChangeState(EnemyState.Idle);
                break;

            case EnemyState.Die:
                break;
        }

        // デバッグ用キー操作
        if(Input.GetKeyDown(KeyCode.A)) // 攻撃
        {
            ChangeState(EnemyState.Attack);
        }
        if (Input.GetKeyDown(KeyCode.S)) // 予兆
        {
            ChangeState(EnemyState.Telegraph);
        }
        // 【To Do】その他のデバッグキーを以下に追加する
        if (Input.GetKeyDown(KeyCode.D)) // 死亡
        {
            ChangeState(EnemyState.Die);
        }
    }

    /// <summary>
    /// ステートを切り替える専用メソッド
    /// 状態が変わった「瞬間」に1回だけ行いたい処理（初期化・演出開始など）はここに書きます。
    /// </summary>
    public void ChangeState(EnemyState newState)
    {
        currentState = newState;
        stateTimer = 0f; // タイマーをリセット

        var animator = GetComponent<Animator>();

        // ステート開始時（Enter）の1回限りの処理
        switch (currentState)
        {
            case EnemyState.Idle:
                // 【Enter処理ガイド】
                // ・待機アニメーションの再生
                // ・攻撃判定（Collider）がもしオンになっていたら確実にオフにする（安全対策）
                
                break;

            case EnemyState.Telegraph:
                // 【Enter処理ガイド】
                // ・構えアニメーションの再生
                // ・視覚的な予兆（マテリアルの色変更、目が光るパーティクル再生など）
                // ・聴覚的な予兆（警告SEの再生）
                animator.SetTrigger("Scream");
                break;

            case EnemyState.Attack:
                // 【Enter処理ガイド】
                // ・攻撃アニメーションの再生
                // ・攻撃判定（HitboxのCollider）を有効化する
                // ・風切り音などの攻撃SE再生
                animator.SetTrigger("BasicAttack");
                break;

            case EnemyState.Stun:
                // 【Enter処理ガイド】
                // ・攻撃判定（HitboxのCollider）を即座に無効化する（重要！）
                // ・パリィ弾かれアニメーションの再生
                // ・ヒットストップやカメラシェイクの呼び出し（ジュース感演出）
                break;

            case EnemyState.Cooldown:
                // 【Enter処理ガイド】
                // ・攻撃判定（HitboxのCollider）を無効化する
                // ・攻撃終了（隙）のアニメーション再生
                break;

            case EnemyState.Die:
                // 死亡アニメーション再生
                animator.SetBool("Die", true);
                break;
        }
    }

    /// <summary>
    /// 外部（プレイヤーのパリィ判定スクリプトなど）から呼び出される公開メソッド
    /// </summary>
    public void OnParried()
    {
        // Attack状態（または受付猶予中）であれば、強制的にStun状態へ遷移させる
        if (currentState == EnemyState.Attack)
        {
            ChangeState(EnemyState.Stun);
        }
    }
}