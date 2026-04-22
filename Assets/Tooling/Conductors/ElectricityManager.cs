using System;
using System.Collections.Generic;
using Tooling.DevConsole;
using UnityEngine;

namespace Tooling.Conductors
{
    public class ElectricityManager : Singleton<ElectricityManager>
    {
        private readonly List<Conductor> _conductors = new();
        private readonly List<PowerSource> _sources = new();
        private readonly HashSet<Conductor> _visited = new();
        private readonly Queue<Conductor> _queue = new();
        private Conductor _lastVisited;

        public List<Conductor> GetConductors() => _conductors;
        public void RegisterConductor( Conductor conductor ) => _conductors.Add( conductor );
        public void UnregisterConductor( Conductor conductor ) => _conductors.Remove( conductor );

        public List<PowerSource> GetPowerSources() => _sources;
        public void RegisterPowerSource( PowerSource source ) => _sources.Add( source );
        public void UnregisterPowerSource( PowerSource source ) => _sources.Remove( source );

        private void Update() => RunFloodFill();

        private void RunFloodFill()
        {
            foreach( var conductor in _conductors )
                conductor.SetPowered( false );

            _visited.Clear();
            _queue.Clear();
            _lastVisited = null;

            foreach( var source in _sources )
            {
                if( source.Conductor is null ) continue;
                if( !_visited.Add( source.Conductor ) ) continue;
                _queue.Enqueue( source.Conductor );
                _lastVisited = source.Conductor;
                _lastVisited.IsLastInCircuit = true;
            }

            while( _queue.Count > 0 )
            {
                var current = _queue.Dequeue();
                if( current is null ) continue;
                current.SetPowered( true );

                foreach( var neighbour in current.Touching )
                    if( neighbour is not null && _visited.Add( neighbour ) )
                    {
                        _queue.Enqueue( neighbour );
                        _lastVisited = neighbour;
                        current.IsLastInCircuit = false;
                        _lastVisited.IsLastInCircuit = true;
                    }

                foreach( var neighbour in current.StaticLinks )
                    if( neighbour is not null && _visited.Add( neighbour ) )
                    {
                        _queue.Enqueue( neighbour );
                        _lastVisited = neighbour;
                        current.IsLastInCircuit = false;
                        _lastVisited.IsLastInCircuit = true;
                    }
            }
        }

        private void OnDrawGizmos()
        {
            if( _lastVisited != null )
            {
                Gizmos.DrawWireCube( _lastVisited.gameObject.transform.position, Vector3.one );
            }
        }
    }
}