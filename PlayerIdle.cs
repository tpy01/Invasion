
using UnityEngine;

public class PlayerIdle : EntityState
{
    public PlayerIdle(PlayerScript player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            OnMoveButtonPressed();
            Debug.Log("WeMoved");
        }
    }


    public void OnMoveButtonPressed()
    {
        stateMachine.ChangeState(player.moveState);
    }

}
