using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MoveToMouse : MonoBehaviour
{
    public static List<MoveToMouse> moveableObjects = new List<MoveToMouse>();
    private Vector3 target;
    private bool selected;
    private NavMeshAgent agent;
    private Color guyBrown;
    public Animator weirdoAnimator;
    public bool speedBoosted;


    void Start()
    {
        moveableObjects.Add(this);
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && selected)
        {
            target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            target.z = transform.position.z;
            agent.SetDestination(target);
            selected = false;
            gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            
            if (!speedBoosted)
            {
                weirdoAnimator.SetBool("IsWalking", true);
            }

            else
            {
                weirdoAnimator.SetBool("IsRunning", true);
            }
        }

        if (speedBoosted)
        {   
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance && agent.velocity.sqrMagnitude == 0f && speedBoosted)
            {
                weirdoAnimator.SetBool("IsRunning", false);
            }

            else
            {
                weirdoAnimator.SetBool("IsRunning", true);
            }
        }

        else if (!speedBoosted)
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance && agent.velocity.sqrMagnitude == 0f && !speedBoosted)
            {
                weirdoAnimator.SetBool("IsWalking", false);
            }

            else
            {
                weirdoAnimator.SetBool("IsWalking", true);
            }
        }    
    }

    private void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(1))
        { 
            selected = true;
            gameObject.GetComponent<SpriteRenderer>().color = Color.green;

            foreach(MoveToMouse obj in moveableObjects)
            {
                if (obj != this)
                {
                    obj.selected = false;
                    obj.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                }
            }
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Speed")
        {
            SpeedPower SP = collision.GetComponent<SpeedPower>();
            SP.parentPowerSpot.activePowers.Remove(collision.gameObject);
            GameManager.Instance.SpeedOn();
            collision.gameObject.SetActive(false);
        }

        if (collision.tag == "Freeze")
        {
            FreezePower FP = collision.GetComponent<FreezePower>();
            FP.parentPowerSpot.activePowers.Remove(collision.gameObject);
            GameManager.Instance.FreezeOn();
            collision.gameObject.SetActive(false);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Objective")
        {
            weirdoAnimator.SetBool("IsWorking", true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Objective")
        {
            weirdoAnimator.SetBool("IsWorking", false);
        }
    }
}
