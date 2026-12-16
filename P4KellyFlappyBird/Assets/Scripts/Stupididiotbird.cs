using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stupididiotbird : MonoBehaviour
{

    private bool isDead = false;
    private Rigidbody2D rb2d;
    public float upForce = 200f;
    private Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //check if my kfc is dead, if so, return and do not allow any further movement
        if (isDead == false)
        {
            //check if the player presses the space bar or clicks the mouse button so my kfc flies
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                //reset the velocity of my kfc to zero
                rb2d.velocity = Vector2.zero;

                //add an upward force to my kfc so it flies up
                rb2d.AddForce(new Vector2(0, upForce));
                //play the flap animation
                anim.SetTrigger("Flap");
            }
        }


        void OnCollisionEnter2D ()
        {
            //if my kfc collides with anything, set isDead to true
            isDead = true;
            //play the die animation
            anim.SetTrigger("Die");
            //stop my kfc from going ANYWHERE
            rb2d.velocity = Vector2.zero;

        }
    }
}