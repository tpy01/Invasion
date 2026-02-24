using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    private StateMachine stateMachine;
    
    public PlayerIdle idleState {  get; private set; }
    public PlayerMoveState moveState { get; private set; }


    private void Awake()
    {
        stateMachine = new StateMachine();

        idleState = new PlayerIdle(this,stateMachine, "Idle");
        moveState = new PlayerMoveState(this,stateMachine, "Moving");
    }
    private void Start()
    {
        stateMachine.Initialize(idleState);
    }
    private void Update()
    {
        stateMachine.currentState.Update();
    }
    public void OnMoveButtonPressed()
    {
        stateMachine.ChangeState(moveState);
    }
}
