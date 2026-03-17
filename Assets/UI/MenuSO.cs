using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu( fileName = "MenuSO", menuName = "Scriptable Objects/MenuSO" )]
public class MenuSO : ScriptableObject
{
    public enum MenuMemberType
    {
        Button,
        SubMenu
    }

    [System.Serializable]
    public struct MenuMember
    {
        public MenuMemberType memberType;
        public string text;

        [ShowIf( "memberType", MenuMemberType.SubMenu )]
        public MenuSO subMenu;

        [ShowIf( "memberType", MenuMemberType.Button )]
        public UnityEvent onPressed;
    }

    public List<MenuMember> m_members;
}
