using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance;

    public int Health = 0;
    [SerializeField] Animator _Animator;
    int IsWalkingXHash;
    int IsWalkingYHash;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
    }
    private void Start()
    {
        GameInputs.OnPlayerIsMoving += MovePlayer;
        GameInputs.OnPlayerStopMoving += NotMoving;
        DimentionManager._Dimention.DimentionSwitched += _Dimention_DimentionSwitched;
        GameInputs.OnDeepDash += DeepDash;
        _Animator = GetComponent<Animator>();
        IsWalkingXHash = Animator.StringToHash("X");
        IsWalkingYHash = Animator.StringToHash("Y");
    }


    bool isDeep = true;
    private void DeepDash()
    {

        var xDeep = 0;
        var zDeep = 0;
        isDeep = !isDeep;
        if (isDeep)
        {
            zDeep = -1;
            xDeep = 1 ; 
        }
        else
        {
            zDeep = 1;
            xDeep = - 1;
        }


        if ( DimentionManager._Dimention.NavDimention == Dimention.x)
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z + zDeep);
        if ( DimentionManager._Dimention.NavDimention == Dimention.z)
            transform.position = new Vector3(transform.position.x + xDeep, transform.position.y, transform.position.z);
    }
    private void FixedUpdate()
    {
        Ground();
    }
    private void MovePlayer(Vector2 moveDirection)
    {
        if (DimentionManager._Dimention.IsOnXy)
            MoveOnX(moveDirection);
        if (DimentionManager._Dimention.IsOnXz)
            MoveOnZ(moveDirection);
    }
    private void NotMoving(Vector2 directionVector)
    {
        if (DimentionManager._Dimention.IsOnXy)
            transform.forward = new Vector3(directionVector.x, 0, 0).normalized;
        if (DimentionManager._Dimention.IsOnXz)
            transform.forward = new Vector3(0, 0, directionVector.y).normalized;

        PlayXAnimation(Vector2.zero);
        PlayZAnimation(Vector2.zero);
    }

    private void MoveOnX(Vector2 directionVector)
    {
        transform.forward = new Vector3(-directionVector.x, 0, 0).normalized;
        PlayXAnimation(directionVector);
    }
    private void MoveOnZ(Vector2 directionVector)
    {
        transform.forward = new Vector3(0, 0, directionVector.x).normalized;
        PlayZAnimation(directionVector);
    }

    private void PlayXAnimation(Vector2 direction)
    {
        _Animator.SetFloat(IsWalkingXHash, direction.x);
    }
    private void PlayZAnimation(Vector2 direction)
    {
        _Animator.SetFloat(IsWalkingYHash, direction.x);
    }

    private void _Dimention_DimentionSwitched(object sender, Dimention e)
    {
        if (e == Dimention.z)
            transform.forward = Vector3.forward;
        if (e == Dimention.x)
            transform.forward = Vector3.right;

    }



    bool isGrounded;
     private void Ground()
     {
         isGrounded = Physics.Raycast(transform.position + new Vector3(0,10,0),
             Vector3.down, out RaycastHit info,
             10
             );
         if (isGrounded)
         {
                 Debug.Log("Hit  ");
             if (info.transform.CompareTag("Ground"))
             {
                /*  Debug.Log("Hit Ground");
                  var hitPoint = info.point;
                  var up = hitPoint.y ;
                  var moveV = new Vector3(transform.position.x, up, transform.position.z);

                  transform.position = moveV; */


             }
         }else
         {
         }
     }
  /*  private void OnEnable()
    {
        GameInputs.OnPlayerIsMoving += Move;
        GameInputs.OnSwitchButtonPressed += Jump;
        GameInputs.OnPlayerStopMoving += ResetMoveDir;


    }


    private void ResetMoveDir(Vector2 dir)
    {
        mov = Vector3.zero;
        noInput = true;
    }

    bool noInput;
    private void Decelerat()
    {
        if(noInput) 
            vitesse -= deseleration * Time.deltaTime;

    }
    private void FixedUpdate()
    {
        Decelerat();
        vitesse = Mathf.Clamp(vitesse, minSpeed, maxSpeed);
        Ground();
        MovePlayer(mov);
    }


    [SerializeField]
   Vector2 gravity = new Vector2(0, -9.8f);
    [SerializeField]
    int jumpForce = 10;
    [SerializeField]
    float deseleration = 8;
    [SerializeField]
    float acceleration = 0.5f;
    [SerializeField]
    float vitesse;
    [SerializeField]
    int speed = 5;
    int maxSpeed = 10;
    int minSpeed = 0;
    Vector2 lastMoveDirection;
    Vector2 mov;
    private void Move(Vector2 direction)
    {
        noInput = false;
        mov = direction;
    }
    //a = v (f) v (i) t (f) t (i)
    private void MovePlayer(Vector2 direction)
    {
         vitesse += speed + (acceleration * Time.deltaTime);

        Vector3 dir = direction * vitesse; 

        transform.position += new Vector3(dir.x, 0, 0);

        lastMoveDirection = direction;
        Debug.Log("Moving");

    }

    private void Jump()
    {
        if (isGrounded)
        {
            Vector2 jumpDirection = ((Vector2)transform.position + Vector2.up).normalized; 
            transform.position += Vector3.up * jumpForce * Time.deltaTime;
        }
    }

    private void ApplyGravity()
    {
        transform.position = (Vector2)transform.position + gravity * Time.deltaTime;
    }*/
}
