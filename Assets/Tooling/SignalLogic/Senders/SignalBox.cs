using System;
using Sirenix.OdinInspector;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.SignalLogic.Senders
{
    [ RequireComponent( typeof(BoxCollider) ) ]
    public class SignalBox : SignalSource
    {
        [ Required, SerializeField ]
        [ MinValue( 1 ), MaxValue( 2 ) ]
        private int playersNeeded = 1;

        [ ReadOnly ]
        private int currentPlayerCount;

        private BoxCollider triggerBox;

        public override bool Value => currentPlayerCount == playersNeeded;

        private PlayerClass playerA;
        private PlayerClass playerB;

        private void Awake()
        {
            triggerBox = GetComponent<BoxCollider>();

            if( triggerBox == null )
                Debug.Log( "SignalBox: Trigger box is null" );

            if( !triggerBox.isTrigger )
                Debug.Log( "SignalBox: Trigger box is not a trigger" );

            if( PairManager.Instance == null ) return;
            var pm = PairManager.Instance;
            if( pm.activePlayer )
                playerA = pm.activePlayer;
            if( pm.inactivePlayer )
                playerB = pm.inactivePlayer;
        }

        private void Update()
        {
            if( triggerBox == null ) return;
            currentPlayerCount = PollPlayerPresence();
        }

        private int PollPlayerPresence()
        {
            var count = 0;
            if( triggerBox.bounds.Contains( playerA.transform.position ) )
                count += 1;
            if( triggerBox.bounds.Contains( playerB.transform.position ) )
                count += 1;
            return count;
        }
    }
}