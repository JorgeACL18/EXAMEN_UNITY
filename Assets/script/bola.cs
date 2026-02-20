using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class BolaGuaoController : MonoBehaviour
{
    public float speed = 0;
    public TextMeshProUGUI distText;
    private Rigidbody rb;
    private float distancia;
    private float moveX;
    private float moveY;

    void Start()
    {
        rb = GetComponent <Rigidbody>();
        SetCountText();
    }

    void OnMove (InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>(); 

        moveX = movementVector.x;
        moveY = movementVector.y;
    }

     void FixedUpdate() 
    {
        Vector3 movement = new Vector3(moveX, 0.0f, moveY);
        rb.AddForce(movement * speed); 
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("enemigo"))
        {
            Destroy(gameObject); 
        }
    }

    void SetCountText()
    {
        GameObject enemigo = GameObject.FindGameObjectWithTag("enemigo");

        distText.text = "Distancia";

        float distancia = Vector3.Distance(transform.position, enemigo.transform.position);
        
        if (distancia < 4)
        {
            distText.text = "El enemigo está cerca";
        }
        else 
        {
            distText.text = "El enemigo está lejos";
        }
    }
}
           // float distancia = Vector3.Distance(rb.transform.position, enemigo.transform.position);

            /*if (distancia < 5.0f)
            {

            }*/