using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public GameObject _tutorialObjects;

    private TutorialBaseState _baseState;

    #region States
    private FirstState _firstState = new();
    #endregion

    private void Start()
    {
        //InitializeState(_firstState); temp comment

        _firstState.manager = this;
    }

    private void Update()
    {
        //_baseState.UpdateState(); temp comment
    }

    private void InitializeState(TutorialBaseState state)
    {
        _baseState = state;
        _baseState.EnterState();
    }

    public void ChangeState(TutorialBaseState state)
    {
        _baseState.ExitState();
        _baseState = state;
        _baseState.EnterState();
    }
    
}
