using UnityEngine;

public abstract class EntityState
{


    protected PlayerScript player;
    protected StateMachine stateMachine;
    protected string stateName;

    public EntityState(PlayerScript player, StateMachine stateMachine, string stateName)
    {

        this.player = player;
        this.stateMachine = stateMachine;
        this.stateName = stateName;
    }   

    public virtual void Enter()
    {
        Debug.Log("I entered " + stateName);
    }

    public virtual void Update()
    {
        Debug.Log("I am running update of " + stateName);
    }

    public virtual void Exit()
    {
        Debug.Log("I exit " + stateName);
    }



}
