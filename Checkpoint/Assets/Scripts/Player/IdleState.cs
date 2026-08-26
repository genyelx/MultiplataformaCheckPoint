using UnityEngine;

public class IdleState : IPlayerState
{
    PlayerController p;
    public IdleState(PlayerController p) { this.p = p; }

    public void Enter()
    {
        p.StopHorizontal();
    }

    public void Tick()
    {
        if (p.jumpPressed && p.IsGrounded())
            p.machine.ChangeState(p.jumpState);
        else if (Mathf.Abs(p.horizontal) > 0.1f)
            p.machine.ChangeState(p.moveState);
    }

    public void FixedTick()
    {
        p.StopHorizontal();
    }

    public void Exit() { }

}
