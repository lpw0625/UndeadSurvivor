using Unity.Collections;
using UnityEngine;

//using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // 플레이어 움직이는 변수 선언

    public Vector2 inputVec;
    public float speed;

    Rigidbody2D rigid;
    SpriteRenderer spriter;
    Animator anim;

    void Awake()
    {

        rigid = GetComponent<Rigidbody2D>(); //<> 컴포넌트를 넣어야 한다 컴포넌트를 가져오는 함수 이기에   
        spriter = GetComponent<SpriteRenderer>(); // SpriteRenderer 변수 선언과 초기화 하기
        anim = GetComponent<Animator>();
    }

   
    void Update()
    {

       inputVec.x = Input.GetAxisRaw("Horizontal");
        inputVec.y = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {

        //// 1. 힘을 준다
        //rigid.AddForce(inputVec);


        //// 2. 속도 제어
        //rigid.linearVelocity = inputVec;


        // 3. 위치 이동
        Vector2 nextVec = inputVec.normalized* speed * Time.fixedDeltaTime; // fixedDeltaTime : 물리 프레임 하나가 소비한 시간.
        rigid.MovePosition(rigid.position + nextVec); // MovePosition은 위치 이동이라 현재 위치(rigid.position)을 더해주어야 한다.
        
    }

     void LateUpdate()
    {
        anim.SetFloat("Speed", inputVec.magnitude);

        if (inputVec.x != 0) {
            spriter.flipX = inputVec.x < 0;
           

        }
        

        
        
    }

    //void OnMove(InputValue value)
    //{
    //    inputVec = value.Get<Vector2>();
    //}
}
