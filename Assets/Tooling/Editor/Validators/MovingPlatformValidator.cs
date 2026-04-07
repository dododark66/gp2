#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor.Validation;
using Tooling.Editor.Validators;
using Tooling.Gates;
using WhileSignaledBehaviour = Tooling.MovingPlatform.WhileSignaledBehaviour;

[ assembly: RegisterValidator( typeof(MovingPlatformValidator) ) ]

namespace Tooling.Editor.Validators
{
    public class MovingPlatformValidator : ValueValidator<MovingPlatform.MovingPlatform>
    {
        protected override void Validate( ValidationResult result )
        {
            if( Value == null ) return;
            if( Value.GetComponent<Gate>() is not null )
                result.AddError( "A MovingPlatform and Gate cannot exist on the same GameObject." );

            if( Value.config == null ) return;

            if( Value.config.Behaviour is WhileSignaledBehaviour { onSignalLoss: WhileSignaledBehaviour.OnSignalLoss.Retreat }
                && Value.spline != null
                && Value.spline.Spline.Closed )
                result.AddError( "Retreat mode is not supported on closed splines. Use Hold mode instead." );
        }
    }
}
#endif