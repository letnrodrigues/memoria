using UnityEngine;

public class GameArea : MonoBehaviour
{
    [SerializeField] public UnityEngine.GameObject cardHolder;
    [SerializeField] public UnityEngine.GameObject grid;

    public Vector3 GetHolderPosition()
    {
        return cardHolder.transform.position;
    }
}
