using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float moveSpeed;
    public Transform leftPoint, rightPoint;

    private bool movingRight;
    private Rigidbody2D RB;
    public SpriteRenderer SR;
    private Animator anim;

    public float moveTime = 2f;
    public float waitTime = 1f;
    private float moveCount;
    private float waitCount;

    void Start()
    {
        RB = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();

        if (leftPoint != null) leftPoint.parent = null;
        if (rightPoint != null) rightPoint.parent = null;

        movingRight = true;
        moveCount = moveTime;
    }

    void Update()
    {
        // Fase de movimiento
        if (moveCount > 0)
        {
            moveCount -= Time.deltaTime;

            if (movingRight)
            {
                RB.linearVelocity = new Vector2(moveSpeed, RB.linearVelocity.y);
                SR.flipX = false;

                if (transform.position.x > rightPoint.position.x)
                    movingRight = false;
            }
            else
            {
                RB.linearVelocity = new Vector2(-moveSpeed, RB.linearVelocity.y);
                SR.flipX = true;

                if (transform.position.x < leftPoint.position.x)
                    movingRight = true;
            }

            // Animación de movimiento
            anim.SetBool("isMoving", true);

            if (moveCount <= 0)
                waitCount = Random.Range(waitTime * 0.75f, waitTime * 1.25f);
        }
        // Fase de espera
        else if (waitCount > 0)
        {
            waitCount -= Time.deltaTime;
            RB.linearVelocity = new Vector2(0f, RB.linearVelocity.y);

            // Animación de espera
            anim.SetBool("isMoving", false);

            if (waitCount <= 0)
                moveCount = Random.Range(moveTime * 0.75f, moveTime * 1.25f);
        }
    }
}
