using System;

namespace Tooling.SignalLogic.Logic
{
    [ Serializable ]
    public abstract class LogicOperation
    {
        public abstract bool Evaluate( int activeInputs, int totalInputs );
    }

    [ Serializable ]
    public class AND_Operation : LogicOperation
    {
        public override bool Evaluate( int activeInputs, int totalInputs )
            => activeInputs == totalInputs;
    }

    [ Serializable ]
    public class OR_Operation : LogicOperation
    {
        public override bool Evaluate( int activeInputs, int totalInputs )
            => activeInputs > 0;
    }

    [ Serializable ]
    public class NOT_Operation : LogicOperation
    {
        public override bool Evaluate( int activeInputs, int totalInputs )
            => activeInputs == 0;
    }

    [ Serializable ]
    public class XOR_Operation : LogicOperation
    {
        public override bool Evaluate( int activeInputs, int totalInputs )
            => activeInputs == 1;
    }
}