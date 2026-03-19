using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Tooling.Conductors
{
    public class ElectricityManager : Singleton<ElectricityManager>
    {
        private void FixedUpdate()
        {
            RunFloodFill();
        }

        private static void RunFloodFill()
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
                if( current is null ) continue;
                current.SetPowered( true );

                var neighbours = current.Touching.Concat( current.StaticLinks );
                foreach( var neighbour in neighbours )
                {
                    if( !visited.Add( neighbour ) ) continue;
                    queue.Enqueue( neighbour );
                }
            }
        }
    }
}