using UnityEngine;

public class JumpState : IPlayerState
{
    PlayerController p;
    bool leftGround;

    public JumpState(PlayerController p) { this.p = p; }

    public void Enter()
    {
        leftGround = false;
        p.Jump();
    }

    public void Tick()
    {
        if (!p.IsGrounded()) leftGround = true;

        if (leftGround && p.IsGrounded() && p.rb.linearVelocity.y <= 0.1f)
        {
            if (Mathf.Abs(p.horizontal) > 0.1f)
                p.machine.ChangeState(p.moveState);
            else
                p.machine.ChangeState(p.idleState);
        }
    }

    public void FixedTick() => p.Move(p.horizontal);
    public void Exit() => p.jumpPressed = false;

}
