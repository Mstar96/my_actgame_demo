using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public Transform cameraTransform;
    public float moveSpeed = 5f;
    [SerializeField]public float jumpForce = 5f;
    private bool isGrounded;
    private Rigidbody rb;
    [SerializeField]GameObject attackHitBox;
        // Start is called before the first frame update
    void Start()
    {
       rb = GetComponent<Rigidbody>(); 
    }

    // Update is called once per frame
    void Update()
    {
        HandleMove();
        HandleJump();
        HandleAttack();
    }
    IEnumerator AttackRoutine(){
        if (attackHitBox == null) yield break;
        attackHitBox.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        attackHitBox.SetActive(false);
    }
    void HandleMove(){
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0;
        camForward.Normalize();
        Vector3 camRight = cameraTransform.right;
        camRight.y = 0;
        camRight.Normalize();
        Vector3 moveDir = camForward * v + camRight * h;

        if(moveDir.sqrMagnitude > 0.01f){
            //transform.Translate(moveDir.normalized * moveSpeed * Time.deltaTime, Space.World);

            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRot,
                    12f * Time.deltaTime
                    );
            transform.Translate(
                    moveDir.normalized * moveSpeed * Time.deltaTime,
                    Space.World
                    );
        }
}
    void HandleJump(){
        bool pressjump = Input.GetKeyDown(KeyCode.Space);
        if(pressjump && isGrounded){
            Debug.Log("jump,noGround");
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }
    void OnCollisionEnter(Collision collision){
        if(collision.gameObject.CompareTag("Ground")){
            Debug.Log("Grounded");
            isGrounded = true;
        }
    }
    void HandleAttack(){
     if(Input.GetMouseButtonDown(0)){
           StartCoroutine(AttackRoutine());
           Debug.Log("attack");
       }
    }
}
