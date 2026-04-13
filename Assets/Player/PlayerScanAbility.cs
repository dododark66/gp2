using System;
using System.Collections.Generic;
using Rendering;
using Sirenix.OdinInspector;
using Tooling.DevConsole;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Player
{
    public class PlayerScanAbility : MonoBehaviour
    {
        private static readonly int ScanOrigin = Shader.PropertyToID( "_OnActivatedPlayerPos" );
        private static readonly int ScanProgression = Shader.PropertyToID( "_ScanProgression" );
        private static readonly int ScanFade = Shader.PropertyToID( "_ScanFade" );
        private static readonly int MaxScanRange = Shader.PropertyToID( "_MaxScanRange" );

        [ Title( "Config" ) ]
        [ SerializeField ]
        [ Range( 0.1f, 10f ), SuffixLabel( "Seconds" ) ]
        public float duration = 1f;

        [ SerializeField ]
        [ SuffixLabel( "Seconds" ) ]
        public float cooldown = 2f;

        [ SerializeField ]
        [ Range( 0.1f, 5f ), SuffixLabel( "Seconds" ) ]
        private float fadeOutDuration = 1.5f;

        [ SerializeField ]
        private float maxRange = 100f;

        [ SerializeField ]
        [ Tooltip( "Controls expansion speed over time. X = time (0-1), Y = speed multiplier" ) ]
        private AnimationCurve expansionCurve = AnimationCurve.EaseInOut( 0f, 0.3f, 1f, 1f );

        [ SerializeField ]
        private ScanTagSettings scanTagSettings;

        private bool shouldScan;
        private PlayerInput scanInput;

        private bool isScanning;
        private bool onCooldown;
        private float progress;
        private float cooldownTimer;
        private bool isFading;
        private float fadeProgress;
        private PlayerMovement selfRef;

        private readonly HashSet<Scannable> activated = new();
        private Scannable[] scannables;
        private Vector3 scanOrigin;

        public void FireScanAbility()
        {
            if( isScanning || onCooldown ) return;
            scannables = FindObjectsByType<Scannable>( FindObjectsInactive.Exclude );

            scanOrigin = selfRef.groundedHit.point;
            activated.Clear();
            Shader.SetGlobalVector( ScanOrigin, scanOrigin );
            Shader.SetGlobalFloat( MaxScanRange, maxRange );
            Shader.SetGlobalFloat( ScanFade, 1f );
            Shader.SetGlobalFloat( ScanProgression, 0f );
            progress = 0f;
            isScanning = true;
        }

        private void Awake()
        {
            ScanInfoTag.Initialize( scanTagSettings );
            selfRef = GetComponent<PlayerMovement>();
            Shader.SetGlobalFloat( ScanFade, 0f );
            Shader.SetGlobalFloat( MaxScanRange, maxRange );
        }

        private void OnScan( InputAction.CallbackContext ctx )
        {
            shouldScan = ctx.ReadValueAsButton();
        }

        private void Update()
        {
            if( shouldScan )
            {
                FireScanAbility();
                shouldScan = false;
            }

            if( onCooldown )
            {
                cooldownTimer -= Time.deltaTime;
                if( cooldownTimer <= 0f )
                    onCooldown = false;
            }

            if( isScanning && scannables != null )
            {
                var speedMultiplier = expansionCurve.Evaluate( progress );
                progress += (Time.deltaTime / duration) * speedMultiplier;
                progress = Mathf.Clamp01( progress );
                Shader.SetGlobalFloat( ScanProgression, progress );

                var currentRadius = progress * maxRange;
                foreach( var scannable in scannables )
                {
                    if( scannable == null || activated.Contains( scannable ) ) continue;
                    if( !(Vector3.Distance( scanOrigin, scannable.transform.position ) <= currentRadius) ) continue;
                    scannable.Activate();
                    activated.Add( scannable );
                }

                if( progress >= 1f )
                {
                    isScanning = false;
                    isFading = true;
                    fadeProgress = 1f;
                    onCooldown = true;
                    cooldownTimer = cooldown;
                }
            }

            if( isFading )
            {
                fadeProgress -= Time.deltaTime / fadeOutDuration;
                fadeProgress = Mathf.Clamp01( fadeProgress );
                Shader.SetGlobalFloat( ScanFade, fadeProgress );

                if( fadeProgress <= 0f )
                    isFading = false;
            }
        }

        public void BindPlayerInput( PlayerInput input )
        {
            scanInput = input;
            scanInput.actions[ "Scan" ].performed += OnScan;
        }
        
        public void UnbindPlayerInput()
        {
            scanInput.actions[ "Scan" ].performed -= OnScan;
        }
    }
}