using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using DoodleStudio95;
using CMF;

namespace DoodleStudioWorld.WorldStudio
{
[RequireComponent(typeof(SimpleDoodlePlayer))]
public class CharacterAnimation : MonoBehaviour
{
    public string animationIdle;
    public string animationWalk;
    public string animationJump;

    public Mover mover;
    Vector3 scale;
    SimpleDoodlePlayer player;
    new string animation;
    Rigidbody rb;
    int lastDirection;
    void OnEnable()
    {
        mover = GetComponentInParent<Mover>();
        if (!mover)
        {
            enabled = false;
            return;
        }
        player = GetComponent<SimpleDoodlePlayer>();
        rb = mover.GetComponent<Rigidbody>();
        scale = transform.localScale;
        
        lastDirection = 1;
        player.flippedX = lastDirection > 0;
        animation = animationIdle;
        
        
        Reset();
    }

    void LateUpdate()
    {
        // float t = 3;
        // var dm = ((Time.time % t) / t) > .5f;
        // if (dm)
        //     mover.SetVelocity(Vector3.right);
        // else
        //     mover.SetVelocity(Vector3.zero);

        // Debug.Log(dm);

        bool grounded = mover.IsGrounded();
        bool moving = rb.linearVelocity.magnitude > 0.01f;

        if (moving)
        {
            var v = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            var dir = Vector3.Scale(
                WorldStudioMain.instance.camera.transform.InverseTransformDirection(v), 
                new Vector3(1, 0, 1)
            ).normalized;

            float deadzone = 0.01f;
            if (Mathf.Abs(dir.x) > deadzone)
                lastDirection = (int)Mathf.Sign(dir.x);
        }

        var anim = animationIdle;

        if (moving)
        {
            if (grounded)
                anim = animationWalk;
            else
                anim = animationJump;
        }
        
        if (animation != anim)
        {
            animation = anim;
            player.SetAnimation(animation);
        }

        player.flippedX = lastDirection < 0;
    }

    internal void Reset()
    {
        player.SetAnimation(animationIdle);
    }
}
}