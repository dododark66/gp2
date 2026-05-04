using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    private Canvas m_canvas;

    [ SerializeField ]
    private TMP_Text m_crosshairText;

    [ SerializeField ]
    private GameObject m_backpackPreview;

    private GameObject m_backpackTarget;

    private GameObject m_previewInstance;
    private AugmentBase m_previewAugment;

    private void Start()
    {
        if( !m_backpackPreview )
        {
            m_backpackPreview = GameObject.Find( "BackpackPreview" );
        }

        m_backpackTarget = m_backpackPreview.transform.Find( "Target" ).gameObject;

        m_canvas = GetComponent<Canvas>();
        ClearPreview();
    }

    private void OnEnable()
    {
        ClearPreview();

        if( !PairManager.Instance )
        {
            Debug.LogError( "IM GOING TO FUCKING KILL YOU WHY DONT YOU EXIST YOU FUCKING BASTARD!!!!!!!!!!" );
        }

        PairManager.Instance.OnPlayerSwap.AddListener( OnPlayerSwap );

        if( PairManager.Instance.activePlayer )
        {
            PlayerClass player = PairManager.Instance.activePlayer;
            player.backPack.OnBackpackedNonStatic.AddListener( OnPlayerBackpack );
        }

        PairManager.Instance.OnPlayerSpawn.AddListener( OnPlayerSpawn );
    }

    private void OnDisable()
    {
        m_canvas.enabled = false;

        ClearPreview();

        PairManager.Instance.OnPlayerSwap.RemoveListener( OnPlayerSwap );
        PairManager.Instance.OnPlayerSpawn.RemoveListener( OnPlayerSpawn );
    }

    private void OnPlayerSpawn( PlayerClass _player )
    {
        if( _player != PairManager.Instance.activePlayer )
        {
            return;
        }

        _player.backPack.OnBackpackedNonStatic.AddListener( OnPlayerBackpack );
    }

    private void OnPlayerSwap( PlayerClass _player )
    {
        ClearPreview();

        _player.otherPlayer.backPack.OnBackpackedNonStatic.RemoveListener( OnPlayerBackpack );
        _player.backPack.OnBackpackedNonStatic.AddListener( OnPlayerBackpack );

        if( _player.backPack.occupied )
        {
            SetBackpackItem( _player.backPack.current.gameObject );
        }
    }

    private void OnPlayerBackpack( GameObject _backpackedItem )
    {
        SetBackpackItem( _backpackedItem );
    }

    private void OnAugmentToggled( bool _active )
    {
        Debug.Log( "TOGGLE BOOM" );
    }

    public void SetCrosshairText( string _text )
    {
        m_crosshairText.text = _text;
    }

    public void SetBackpackItem( GameObject _backpackedItem )
    {
        ClearPreview();
        if( !_backpackedItem )
        {
            return;
        }

        m_previewInstance = Instantiate( _backpackedItem, m_backpackTarget.transform );

        foreach( ParticleSystem particle in m_previewInstance.GetComponentsInChildren<ParticleSystem>() )
        {
            Destroy( particle.gameObject );
        }

        foreach( MonoBehaviour script in m_previewInstance.GetComponentsInChildren<MonoBehaviour>() )
        {
            if( script is AugmentBase )
            {
                continue;
            }

            Destroy( script );
        }

        foreach( Animator animator in m_previewInstance.GetComponentsInChildren<Animator>() )
        {
            animator.enabled = false;
        }

        foreach( Rigidbody rb in m_previewInstance.GetComponentsInChildren<Rigidbody>() )
        {
            Destroy( rb );
        }

        foreach( Collider col in m_previewInstance.GetComponentsInChildren<Collider>() )
        {
            Destroy( col );
        }

        if( m_previewInstance.TryGetComponent( out AugmentBase augment ) )
        {
            m_previewAugment = augment;
            // augment.OnToggled
        }

        if( m_previewInstance.TryGetComponent( out GrabInfo grabInfo ) )
        {
            m_backpackTarget.transform.localScale = grabInfo.m_previewScale;
            m_backpackTarget.transform.SetLocalPositionAndRotation( grabInfo.m_previewPosition,
                Quaternion.Euler( grabInfo.m_previewRotation ) );
        }

        SetLayerRecursively( m_previewInstance, m_backpackTarget.layer );

        foreach( Renderer childRenderer in m_previewInstance.GetComponentsInChildren<Renderer>() )
        {
            childRenderer.enabled = true;
        }
    }

    public void ClearPreview()
    {
        if( m_previewAugment )
        {
            m_previewAugment.OnToggled.RemoveListener( OnAugmentToggled );
        }

        m_previewAugment = null;

        if( m_previewInstance )
        {
            Destroy( m_previewInstance );
        }

        if( m_backpackTarget )
        {
            for( int i = 0; i < m_backpackTarget.transform.childCount; i++ )
            {
                Destroy( m_backpackTarget.transform.GetChild( i ).gameObject );
            }
        }

        // augmentSlotText.text = "NO AUGMENT.";
        // augmentSlotCurrentStatusText.text = "";
    }

    private void SetLayerRecursively( GameObject obj, int layer )
    {
        obj.layer = layer;

        if( obj.name.Contains( "viewmodel" ) )
        {
            Destroy( obj );
            return;
        }

        foreach( Transform child in obj.transform )
        {
            SetLayerRecursively( child.gameObject, layer );
        }
    }
}