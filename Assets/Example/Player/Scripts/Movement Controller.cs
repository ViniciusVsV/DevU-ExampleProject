using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class MovementController : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Transform tr;


    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private Vector2 groundCheckBoxSize;
    [SerializeField] private LayerMask groundLayerMask;
    private bool isGrounded;



    public int moveDirection;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        tr = GetComponent<Transform>();
    }





    //----- Fazendo o objeto andar -----
    private void FixedUpdate()
    {
        //Pega a direção de movimento do objeto

        //Aplica uma força horizontal no objeto de acordo com a direção de movimento

    }




    //----- Fazendo o objeto pular -----
    private void Update()
    {

    }
    public void Jump()
    {
        //Verifica se está no chão

        // Se estiver no chão, aplica uma força para cima no objeto

    }

















    //rb.linearVelocityX = moveDirection* 6;

    //rb.linearVelocityY = 0;
    //rb.AddForce(playerBehaviourData.jumpForce* Vector2.up, ForceMode2D.Impulse);
    //isGrounded = Physics2D.OverlapBox(groundCheckPoint.position, groundCheckBoxSize, 0f, groundLayerMask);
}