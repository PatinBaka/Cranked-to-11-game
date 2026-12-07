using UnityEngine;

public abstract class GameState
{
    protected GameManager gm;
    public GameState(GameManager gm)
    {
        this.gm = gm;
    }

    public virtual void Enter() { }

    public virtual void Update() { }
    public virtual void FixedUpdate() { }

    public virtual void Exit() { }

}
