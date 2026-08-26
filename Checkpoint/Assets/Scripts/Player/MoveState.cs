using UnityEngine;

public class MoveState : IPlayerState
{
    PlayerController p;
    public MoveState(PlayerController p) { this.p = p; }

    public void Enter() { }

    public void Tick()
    {
        if (p.jumpPressed && p.IsGrounded())
            p.machine.ChangeState(p.jumpState);
        else if (Mathf.Abs(p.horizontal) <= 0.1f)
            p.machine.ChangeState(p.idleState);
    }

    public void FixedTick()
    {
        p.Move(p.horizontal);
    }

    public void Exit() { }

}
