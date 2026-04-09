using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
  
    //[SerializeField] private float moveSpeed = 5f;
    //private Rigidbody2D _rb2;
    //private PlayerInput _playerInput;
    //private InputAction _moveaction;//用于接受键位信息
    
    void Start()
    {
        //_rb2 = GetComponent<Rigidbody2D>();
        //_playerInput = GetComponent<PlayerInput>();
        //_moveaction = _playerInput.actions["Move"];
        
    }

    // Update is called once per frame
    void Update()
    {
        //Vector2 move = _moveaction.ReadValue<Vector2>();
        //_rb2.velocity = move * moveSpeed;
        if (Input.GetKeyDown(KeyCode.A))
        {
            print("1");
           // gameObject.SetActive(true);
        }
    }
    
}
