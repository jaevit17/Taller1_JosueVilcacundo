using UnityEngine;


public class NewMonoBehaviourScript : MonoBehaviour{
    //VARAIBLES
    private Rigidbody2D rd;
    public float moveSpeed=5f;
    public float jumpForce=7f;
    private bool isGrounded;
    private Animator animator;
    private bool facinRight=true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        rd=GetComponent<Rigidbody2D>();
        animator=GetComponent<Animator>();
    }

    // Update is called once per frame------------------------------------------------------------
    void Update(){
    float move=Input.GetAxis("Horizontal");
    float speedAnimation=Mathf.Abs(move);
    animator.SetFloat("Speed",speedAnimation);
    rd.linearVelocity=new Vector2(move*moveSpeed,rd.linearVelocity.y);

    //GIRO DE VISTA DE PERSONAJE
    if(move>0 && !facinRight){
            Flip();
        }else if(move<0 && facinRight){
            Flip();
        }


    //SALTO
    if(Input.GetKeyDown(KeyCode.Space) && isGrounded){
            rd.AddForce(Vector2.up*jumpForce,ForceMode2D.Impulse);
            isGrounded=false;
            animator.SetBool("isJump",true);
        }  
    }
    //----------------------------------------------------------------------------------------------
    void OnCollisionEnter2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Ground")){
            isGrounded=true;
            animator.SetBool("isJump",false);
        }
    }
    void OnCollisionExit2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Ground")){
            isGrounded=false;
        }
    }

    void Flip(){
        facinRight= !facinRight;
        Vector3 scale=transform.localScale;
        scale.x *=-1;
        transform.localScale=scale;
    }
}
