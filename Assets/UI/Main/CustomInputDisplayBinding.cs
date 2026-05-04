using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[UxmlObject]
public partial class CustomInputDisplayBinding : CustomBinding
{
    public enum Device
    {
        Keyboard,
        Gamepad
    }

    [ UxmlAttribute ]
    public Device device;

    private InputDevice inputDevice;

    public CustomInputDisplayBinding()
    {
        updateTrigger = BindingUpdateTrigger.OnSourceChanged;
    }

    protected override void OnDataSourceChanged( in DataSourceContextChanged context )
    {
        VisualElement element = context.targetElement;
        object data = element.dataSource;
        if( element.dataSource == null )
        {
            DataSourceContext parentContext = element.GetHierarchicalDataSourceContext();
            data = parentContext.dataSource;
        }

        if( data != null )
        {
            if( data is InputAction inputAction )
            {
                InputBinding? binding = GetBindingForDevice( inputAction, Keyboard.current );
                string value = "";
                if(binding != null && binding.Value.isComposite )
                {
                    value = binding.Value.name;
                }
                else if(binding != null)
                {
                    value = binding.Value.ToDisplayString();
                }
                ConverterGroups.TrySetValueGlobal( ref element, context.bindingId, value, out var errcode );
            }
        }
    }

    InputBinding? GetBindingForDevice(InputAction action, InputDevice device)
    {
        if( device == null )
        {
            return null;
        }

        for( int i = 0; i < action.bindings.Count; i++ )
        {
            if(action.bindings[i].groups.Contains( device.name ) )
            {
                return action.bindings[ i ];
            }
        }

        return null;
    }
}
