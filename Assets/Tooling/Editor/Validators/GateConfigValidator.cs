#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor.Validation;
using Tooling.Editor.Validators;
using Tooling.Gates;

[ assembly: RegisterValidator( typeof(GateConfigValidator) ) ]

namespace Tooling.Editor.Validators
{
    public class GateConfigValidator : ValueValidator<GateConfig>
    {
        protected override void Validate( ValidationResult result )
        {
            if( Value == null ) return;

            switch( Value.gateBehaviour )
            {
                case null:
                    result.AddError( "Gate has no behaviour assigned, pick a gate mode." );
                    return;
                case TimedGateBehaviour { openDuration: <= 0.1f }:
                    result.AddError( "Timed gate duration is too short — minimum 0.1 seconds." );
                    break;
                case MultiSignalGateBehaviour { requiredSignals: < 2 }:
                    result.AddError( "Multi-signal gate must require at least 2 signals." );
                    break;
                case MultiSignalGateBehaviour { ThenBehaveAs: null }:
                    result.AddError( "Multi-signal gate type must be specified." );
                    break;
                case MultiSignalGateBehaviour { ThenBehaveAs: MultiSignalGateBehaviour }:
                    result.AddError( "Do not nest these >:(" );
                    break;
            }
        }
    }
}
#endif