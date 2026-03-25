#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor.Validation;
using Tooling.Editor.Validators;
using Tooling.Gates;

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
        }
    }
}
#endif