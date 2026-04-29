#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor.Validation;
using Tooling.Editor.Validators;
using Tooling.SignalLogic.Logic;

[ assembly: RegisterValidator( typeof(LogicOperationValidator) ) ]

namespace Tooling.Editor.Validators
{
    public class LogicOperationValidator : ValueValidator<LogicNode>
    {
        protected override void Validate( ValidationResult result )
        {
            if( Value == null ) return;

            switch( Value.Mode )
            {
                case LogicNodeMode.Operation:
                    if( Value.LogicOperation == null )
                        result.AddError( "You must assign a logic operation to a logic node" );
                    break;

                case LogicNodeMode.SRLatch:
                    if( Value.SetInput == null )
                        result.AddError( "SR latch is missing its Set input" );
                    if( Value.ResetInput == null )
                        result.AddError( "SR latch is missing its Reset input" );
                    break;
                default: break;
            }
        }
    }
}
#endif