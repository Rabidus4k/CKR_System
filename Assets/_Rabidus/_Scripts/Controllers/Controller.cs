using UnityEngine;

public abstract class Controller : MonoBehaviour
{
    [SerializeField] protected View _view;
    protected Model _model;
}
