using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    int speed=5;
    Rigidbody ballRb;
    const int DEATH_Z=-6;
    public GameController controller;
    // Start is called before the first frame update
    void Start()
    {
        ballRb =GetComponent<Rigidbody>();
        ballRb.AddForce(0,0,-speed, ForceMode.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            ballRb.AddForce(0,0,-speed/5);
        }
        if (transform.position.z < DEATH_Z)
        {
            controller.ManageRestart(true);
        }
    }
    void FixedUpdate()
    {
        ballRb.velocity = ballRb.velocity.normalized *speed;
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            var initialDir=transform.position-collision.transform.position;
            initialDir.x+=collision.rigidbody.velocity.x*0.3f;

            ballRb.velocity = initialDir.normalized*speed;
        }   
    }
}
