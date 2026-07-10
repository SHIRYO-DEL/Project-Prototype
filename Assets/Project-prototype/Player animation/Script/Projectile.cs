using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;
    private float direction;
    private bool hit;
    private float lifetime;

    private Animator anim;
    private BoxCollider2D boxCollider;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (hit) return;
        float movementSpeed = speed * Time.deltaTime * direction;
        transform.Translate(movementSpeed, 0, 0);

        lifetime += Time.deltaTime;
        if (lifetime > 5) gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Projectile hit: " + collision.name);

        if (collision.CompareTag("Player"))
            return;

        hit = true;
        boxCollider.enabled = false;
        anim.SetTrigger("explode");

        if(collision.tag == "Enemy")
       collision.GetComponent<Health>().TakeDamage(1);
    }

    public void SetDirection(float _direction)
    {
        lifetime = 0;
        direction = _direction;
        gameObject.SetActive(true);

        hit = false;
        boxCollider.enabled = true;

        // Fireball sprite faces LEFT by default
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);

        if (_direction > 0)
            scale.x = -scale.x;   // Face RIGHT
        else
            scale.x = Mathf.Abs(scale.x); // Face LEFT

        transform.localScale = scale;
    }
    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
