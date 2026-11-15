using UnityEngine;

public class FirstState : TutorialBaseState
{
    private GameObject _screenThingy;
    public TutorialManager manager; 

    public override void EnterState()
    {
        Debug.Log("tutorial kruto");
    }

    public override void ExitState()
    {
        throw new System.NotImplementedException();
    }

    public override void UpdateState()
    {
        throw new System.NotImplementedException();
    }
}
