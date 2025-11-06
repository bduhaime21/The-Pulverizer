public abstract class BaseState
{
    public EnemyController enemy;
    public StateMachine stateMachine;

    public abstract void Enter();

    public abstract void Perform();

    public abstract void Exit();
}