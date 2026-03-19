#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor.Validation;
using Tooling.SignalLogic.Logic;

[ assembly: RegisterValidator( typeof(LogicOperationValidator) ) ]

namespace Tooling.SignalLogic.Logic
{
    public class LogicOperationValidator : ValueValidator<LogicNode>
    {
        protected override void Validate( ValidationResult result )
        {
            if( Value == null ) return;
            if( Value.LogicOperation == null )
                result.AddError( "You must assign a logic operation to a logic node" );
        }
    }
}
#endif