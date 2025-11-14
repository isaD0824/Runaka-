using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    [Header("Movimiento")]
    public float moveSpeed;

    [Header("Salto")]
    private bool canDoubleJump;
    public float jumpForce;
    public float bounceForce;

    [Header("Componentes")]
    public Rigidbody2D RB;

    [Header("Animator")]
    public Animator anim;
    private SpriteRenderer SR;

    public AudioSource footstepAudio;


    [Header("Grounded")]

    private bool isGrounded;
    public Transform groundCheckpoint;
    public LayerMask whatIsGround;

    public float knockBackLength, knockBackForce;
    private float knockBackCounter;

    private void Awake()
    {
        instance = this;
    }


    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        SR = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (knockBackCounter <= 0)
        {
            RB.linearVelocity = new Vector2(moveSpeed * Input.GetAxisRaw("Horizontal"), RB.linearVelocity.y);


            isGrounded = Physics2D.OverlapCircle(groundCheckpoint.position, .2f, whatIsGround);

            if (isGrounded)
            {
                canDoubleJump = true;
            }

            if (Input.GetButtonDown("Jump"))
            {
                if (isGrounded)
                {
                    RB.linearVelocity = new Vector2(RB.linearVelocity.x, jumpForce);
                    AudioManager.instance.PlaySFX(2);
                }
                else
                {
                    if (canDoubleJump)
                    {
                        RB.linearVelocity = new Vector2(RB.linearVelocity.x, jumpForce);
                        AudioManager.instance.PlaySFX(2);
                        canDoubleJump = false;
                    }
                }
            }

            if (RB.linearVelocity.x < 0)
            {
                SR.flipX = true;
            }
            else if (RB.linearVelocity.x > 0)
            {
                SR.flipX = false;
            }
        }
        else
        {
            knockBackCounter -= Time.deltaTime;

            if (!SR.flipX)
            {
                RB.linearVelocity = new Vector2(-knockBackForce, RB.linearVelocity.y);
            }
            else
            {
                RB.linearVelocity = new Vector2(knockBackForce, RB.linearVelocity.y);
            }
        }

        anim.SetFloat("moveSpeed", Mathf.Abs(RB.linearVelocity.x));
        anim.SetBool("isGrounded", isGrounded);

        if (isGrounded && Mathf.Abs(RB.linearVelocity.x) > 0.1f)
        {
            if (!footstepAudio.isPlaying)
            footstepAudio.Play();
        }
        else
        {
           if (footstepAudio.isPlaying)
           footstepAudio.Stop();
        }
    }
    public void Knockback()
    {
        knockBackCounter = knockBackLength;
        RB.linearVelocity = new Vector2(0f, knockBackForce);
    }

    public void Bounce()
    {
        RB.linearVelocity = new Vector2(RB.linearVelocity.x, bounceForce);
    }
}
