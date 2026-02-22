using System.Collections.Generic;
using System.Linq;

public class StateMachine<TState, TComand>
{
    private TState _currentState;
    private List<Transition<TState, TComand>> _transitions = new List<Transition<TState, TComand>>();
    private Dictionary<TState, IState> _states = new Dictionary<TState, IState>();

    public StateMachine(Dictionary<TState, IState> states, List<Transition<TState, TComand>> transitions)
    {
        _states = states;
        _transitions = transitions;
    }

    public TState CurrentState { get => _currentState; }

    private TState GetNextState(TComand command)
    {
        var v = _transitions.FirstOrDefault(x => command.Equals(x.command) && _currentState.Equals(x.currentState));
        if (v == null)
        {
            return default;
        }
        return v.nextState;
    }

    private IState GetState(TState state)
    {
        return _states[state];
    }

    public IState GetNextStateByCommand(TComand command)
    {
        TState stateEnum = GetNextState(command);
        IState nextState = GetState(stateEnum);
        _currentState = stateEnum;
        return nextState;
    }

}

public class Transition<TState, TComand>
{
    public TState currentState;
    public TState nextState;
    public TComand command;

    public Transition(TState currentState, TState nextState, TComand command)
    {
        this.currentState = currentState;
        this.nextState = nextState;
        this.command = command;
    }
}
