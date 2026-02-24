using UnityEngine;

public class PlayerMoveState : EntityState
{
    public PlayerMoveState(PlayerScript player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }
    public override void Update()
    {
        base.Update();
        if (Input.touchCount == 0)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
    }
