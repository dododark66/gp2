using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSettings", menuName = "Scriptable Objects/PlayerSettings")]
public class PlayerSettings : ScriptableObject
{
    [ Header( "Movement Settings" ) ]
    [ SerializeField ]
    private float MoveSpeed;
}
