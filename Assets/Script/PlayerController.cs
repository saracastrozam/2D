using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //movimientoderechaIzquier
    private Rigidbody2D rb;
    public float speed;
    public InputActionReference moveAction;
    private Vector2 moveInput;
    public InputActionReference jumpAction;
    public float jumpForce;

    public Transform groundCheck;
    public float groundRadius;
    public LayerMask groundLayer;
    private bool isGrounded;

    public Animator anim;


    
    public int life;
    public bool isDie = false;
    //public TMP_Text lifeText;
    

    private void OnEnable()
    {
        moveAction.action.Enable(); 
        jumpAction.action.Enable(); 
    }
    private void OnDisable(){moveAction.action.Disable(); jumpAction.action.Disable(); }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        life = 5;
        
    }

    void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();

        if (moveInput.x > 0f)
            transform.localScale = new Vector3(1f, 1f, 1f);
        else if (moveInput.x < 0f)
            transform.localScale = new Vector3(-1f, 1f, 1f);

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
        if (jumpAction.action.WasPressedThisFrame()&& isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            anim.SetTrigger("Jump");
        }
        rb.linearVelocityX = moveInput.x * speed;
        anim.SetFloat("Move", moveInput.x);   

    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.olive;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
    private void OnTriggerEnter2D(Collider2D papa)
    {
        if (papa.CompareTag("Cube"))
        {
            life -= 1;
            Debug.Log("La vida del jugador es" + life);
            if (life == 0)
            {
                Die();
            }
        }

    
    }

    void Die()
    {
                Destroy(gameObject);
        isDie = true;

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("saliendo");
    }
}
