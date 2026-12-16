using UnityEngine;

//敵の弾の挙動を制御するクラス。
[RequireComponent(typeof(Rigidbody))]
public class EnemyBullet : MonoBehaviour
{
    //判定から外す床オブジェクトの先頭。
    [SerializeField] string m_groundNamePrefix = "土台";

    //弾が消えるまでの時間。
    [SerializeField] float m_lifetimeSeconds = 5f;

    //Playerに当たった時に与えるダメージ。
    int m_damageAmount;

    Rigidbody m_rigidbody;

    private void Awake()
    {
        //Rigidbodyコンポーネントを取得する。
        m_rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        //生成から一定時間後に弾を消す。
        Destroy(gameObject, m_lifetimeSeconds);
    }

    //発射時に敵から呼ばれる。速度とダメージを設定する。
    public void Initialize(float speed, int damageamount)
    {
        m_damageAmount = damageamount;
        //弾の正面咆哮へ速度を加える。
        m_rigidbody.linearVelocity = transform.forward * speed;
    }

    void OnTriggerEnter(Collider other)
    {
        //ほかのTriggerには反応しない。
        if (other.isTrigger) return;

        //床には当たらないものとして扱う。
        if (other.gameObject.name.StartsWith(m_groundNamePrefix)
        || other.transform.root.name.StartsWith(m_groundNamePrefix)) return;

        //ダメージを受けられる相手なら、ダメージを与えて消える。
        IDamageable target = other.GetComponentInParent<IDamageable>();

        //敵の体は素通りする。
        if (target is EnemyBase) return;

        //敵以外でダメージを受けられる相手なら、ダメージを与えて消える。
        if (target != null)
        {
            target.TakeDamage(m_damageAmount);
            Destroy(gameObject);
            return;
        }

        //壁などに当たってたら消える。
        Destroy(gameObject);
    }
}