using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Tooling.Conductors
{
    public class ElectricityManager : MonoBehaviour
    {
        private static ElectricityManager _instance;
        public static ElectricityManager Instance => _instance;

        private void Awake()
        {
            if( _instance is not null && _instance != this )
            {
                Destroy( gameObject );
                return;
            }

            _instance = this;
        }

        private void FixedUpdate()
        {
            RunFloodFill();
        }

        private void RunFloodFill()
        {
            var allConductors = FindObjectsByType<Conductor>( FindObjectsSortMode.None );
            foreach( var conductor in allConductors )
                conductor.SetPowered( false );

            var allSources = FindObjectsByType<PowerSource>( FindObjectsSortMode.None );
            var visited = new HashSet<Conductor>();
            var queue = new Queue<Conductor>();


            foreach( var source in allSources )
            {
                if( source.Conductor is null ) continue;
                queue.Enqueue( source.Conductor );
                visited.Add( source.Conductor );
            }

            while( queue.Count > 0 )
            {
                var current = queue.Dequeue();
                current.SetPowered( true );

                var neighbours = current.Touching.Concat( current.StaticLinks );
                foreach( var neighbour in neighbours )
                {
                    if( visited.Contains( neighbour ) ) continue;
                    visited.Add( neighbour );
                    queue.Enqueue( neighbour );
                }
            }
        }
    }
}