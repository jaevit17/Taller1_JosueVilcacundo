
using UnityEngine;

public class EnemyPatrol : MonoBehaviour{
    //VARIABLES
    [Header("Ajustes de Movimiento")]
    public float speed=5f;
    private bool movingRight=true;

    [Header("Detectores")]
    public Transform groundCheck;
    public float distanceToGround=1.5f;
    public float distanceToWall=1.5f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;

    // START
    void Start(){
        rb=GetComponent<Rigidbody2D>();
    }

    // UPDATE
    void Update(){
        rb.velocity=new Vector2(movingRight?speed : -speed , rb.velocity.y);
        Vector2 direction=movingRight?Vector2.right : Vector2.left;
        //rayo sensor suelo
        RaycastHit2D isGroundAhead=Physics2D.Raycast(groundCheck.position,Vector2.down,distanceToGround,groundLayer);
        //rayo sensor izq-der
        RaycastHit2D isWallsAhead=Physics2D.Raycast(transform.position,direction,distanceToWall,groundLayer);
        //funcion para saber cuando voltearse o cuando no
        if (isGroundAhead.collider==null ||isWallsAhead.collider!=null){
            Flip();
        }

    }
    
    //METODOS
    void Flip(){
        movingRight=!movingRight;
        Vector3 scale=transform.localScale;
        scale.x*=-1;
        transform.localScale=scale;
    }

    //dibuja sensores para visualizacion
    private void OnDrawGizmos(){
        Gizmos.color=Color.red;
        if (groundCheck != null){
            Gizmos.DrawRay(groundCheck.position,Vector2.down*distanceToGround);
        }
        Vector2 direction=movingRight?Vector2.right:Vector2.left;
        Gizmos.DrawRay(transform.position,direction*distanceToWall);
    }
}
