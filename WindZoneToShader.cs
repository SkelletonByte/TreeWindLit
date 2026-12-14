using UnityEngine;

namespace TreeWindLit
{
    /// <summary>
    /// Reads a Unity WindZone and publishes its values as global shader variables
    /// used by the "Tree Wind Lit/URP Lit Wind" shader.
    /// Add this component to the same GameObject as the WindZone.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(WindZone))]
    [AddComponentMenu("Tree Wind Lit/Wind Zone To Shader")]
    public class WindZoneToShader : MonoBehaviour
    {
        static readonly int WindDirectionId = Shader.PropertyToID("_GlobalWindDirection");
        static readonly int WindParamsId = Shader.PropertyToID("_GlobalWindParams");
        static readonly int WindZonePosId = Shader.PropertyToID("_GlobalWindZonePos");

        WindZone zone;

        void OnEnable()
        {
            zone = GetComponent<WindZone>();
            Apply();
        }

        void OnDisable()
        {
            // No wind when the zone is disabled
            Shader.SetGlobalVector(WindParamsId, Vector4.zero);
        }

        void Update()
        {
            Apply();
        }

        void Apply()
        {
            if (zone == null) zone = GetComponent<WindZone>();
            if (zone == null) return;

            Vector3 dir = transform.forward;
            Shader.SetGlobalVector(WindDirectionId, new Vector4(dir.x, dir.y, dir.z, 0f));

            // x: turbulence, y: pulse magnitude, z: pulse frequency, w: main
            Shader.SetGlobalVector(WindParamsId, new Vector4(
                zone.windTurbulence,
                zone.windPulseMagnitude,
                zone.windPulseFrequency,
                zone.windMain));

            // Spherical mode: radius > 0, Directional mode: 0
            float radius = zone.mode == WindZoneMode.Spherical ? zone.radius : 0f;
            Vector3 p = transform.position;
            Shader.SetGlobalVector(WindZonePosId, new Vector4(p.x, p.y, p.z, radius));
        }
    }
}