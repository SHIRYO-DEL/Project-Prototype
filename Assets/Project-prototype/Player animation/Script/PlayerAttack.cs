using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject[] fireballs;

    private Animator anim;
    private PlayerMovement playerMovement;
    private float cooldownTimer = Mathf.Infinity;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (Input.GetMouseButton(0) && cooldownTimer > attackCooldown && playerMovement.canAttack())
            Attack();
        cooldownTimer += Time.deltaTime;
    }


    private void Attack()
    {
        anim.SetTrigger("attack");
        cooldownTimer = 0f;

        fireballs[FindFireball()].transform.position = firePoint.position;

        if (playerMovement.IsFacingRight())
            fireballs[FindFireball()].GetComponent<Projectile>().SetDirection(1f);
        else
            fireballs[FindFireball()].GetComponent<Projectile>().SetDirection(-1f);
    }

    private int FindFireball()
    {
        for (int i = 0; i < fireballs.Length; i++)
        {
            if (!fireballs[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}
