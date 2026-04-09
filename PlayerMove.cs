using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UIElements;

public class PlayerMove : MonoBehaviour
{
    // Start is called before the first frame update
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
   
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }
    public void Move()
    {
        //if (Input.GetKeyDown(KeyCode.W))
        //{
        //    transform.position = new Vector3(transform.position.x, transform.position.y + moveSpeed, transform.position.z);
        //}
        //if (Input.GetKeyDown(KeyCode.S))
        //{

        //    transform.position = new Vector3(transform.position.x, transform.position.y - moveSpeed, transform.position.z);
        //}
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector2 move = new Vector2(h, v);
        if (move.magnitude > 1)
        {
            move.Normalize();
        }

        rb.velocity = move * moveSpeed;
    }
}
