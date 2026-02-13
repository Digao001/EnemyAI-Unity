using UnityEngine;

public class FollowEnemy : MonoBehaviour
{
    protected Transform target;
    protected SpriteRenderer spriteR;
    protected Animator anim;
    [SerializeField]private LayerMask playerLayer;
    [SerializeField] private Transform hitBox;
    private float distance;
    private float range = 5f;
    private float rangeAtk = 0.5f;
    private float speed = 2.5f;
    public bool followOff = false;

    private void Start()
    {
        spriteR = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        hitBox = transform.Find("HitBox");
    }
    private void Update()
    {
        if (target == null) return;
        distance = Vector2.Distance(this.transform.position, target.position);
        AlterFace();

        if (distance < range)
        {
            FollowPlayer();

        }

        if(distance < rangeAtk)
        {
            HitBoxAtk();
        }

        if (distance > rangeAtk)
        {
            followOff = false;
        }

        anim.SetBool("idle", distance > range);
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            target = collision.gameObject.transform;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, rangeAtk);

        if (hitBox == null) return;

        Vector2 dir = spriteR != null && spriteR.flipX ? Vector2.left : Vector2.right;

        Gizmos.color = Color.red;

        Gizmos.DrawLine(
            hitBox.position,
            hitBox.position + (Vector3)dir * 2f
        );

    }

    private void FollowPlayer()
    {
        if (followOff) return;

        transform.position = Vector2.MoveTowards
            (transform.position,
            target.position,
            speed * Time.deltaTime);
            anim.SetBool("walk", distance < range && distance > rangeAtk);
    }

    private void AlterFace()
    {
        spriteR.flipX = transform.position.x > target.position.x;
        
    }

    private void HitBoxAtk()
    {
        if (hitBox == null) return;

        Vector2 dir = spriteR != null && spriteR.flipX ? Vector2.left : Vector2.right;
        RaycastHit2D hit = Physics2D.Raycast(
            hitBox.position, 
            dir, 
            1f, 
            playerLayer);

        if (hit) 
        {
            followOff = true;
            anim.Play("atk");
            CombatAction.OnEnemyHit?.Invoke(this.gameObject);
        }
    }

}
