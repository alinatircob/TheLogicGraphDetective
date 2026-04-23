namespace The_Detective.Core.States
{
    public interface IGameState
    {
        void EnterState(GameStateManager manager);
        void UpdateState(GameStateManager manager);
        void ExitState(GameStateManager manager);
    }

    public class InvestigationState : IGameState
    {
        public void EnterState(GameStateManager manager) 
        { 
            UnityEngine.Debug.Log("Sistem: Modul Investigație ACTIVAT."); 
        }

        public void UpdateState(GameStateManager manager) { }

        public void ExitState(GameStateManager manager) { }
    }

    public class MindPalaceState : IGameState
    {
        public void EnterState(GameStateManager manager) 
        { 
            UnityEngine.Debug.Log("Sistem: Intrare în Mind Palace."); 
        }

        public void UpdateState(GameStateManager manager) { }

        public void ExitState(GameStateManager manager) { }
    }

    public class GameStateManager
    {
        public IGameState CurrentState { get; private set; }

        public void ChangeState(IGameState newState)
        {
            CurrentState?.ExitState(this);
            CurrentState = newState;
            CurrentState?.EnterState(this);
        }

        public void Update()
        {
            CurrentState?.UpdateState(this);
        }
    }
}