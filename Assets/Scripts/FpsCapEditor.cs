using UnityEngine;

[ExecuteInEditMode]
public class FpsCapEditor : MonoBehaviour
{

    [SerializeField] private int _frameRate = 60;
    private void Start()
    {
#if UNITY_EDITOR
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = _frameRate;
#endif
    }
}
