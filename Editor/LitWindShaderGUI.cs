// Place this file inside an "Editor" folder.
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace TreeWindLit
{
    /// <summary>
    /// Material inspector for "Tree Wind Lit/URP Lit Wind".
    /// Draws all visible shader properties and keeps the material keywords in sync.
    /// </summary>
    public class LitWindShaderGUI : ShaderGUI
    {
        public override void OnGUI(MaterialEditor editor, MaterialProperty[] props)
        {
            foreach (var p in props)
            {
                if ((p.propertyFlags & ShaderPropertyFlags.HideInInspector) != 0) continue;
                editor.ShaderProperty(p, p.displayName);

                if (p.name == "_HeightOffset")
                    DrawAutoDetectButton(editor);
            }

            EditorGUILayout.Space();
            editor.RenderQueueField();
            editor.EnableInstancingField();
            editor.DoubleSidedGIField();

            foreach (Object target in editor.targets)
            {
                if (target is Material m) UpdateKeywords(m);
            }
        }

        static void DrawAutoDetectButton(MaterialEditor editor)
        {
            if (!GUILayout.Button(new GUIContent("Auto-detect Height From Selected Object",
                    "Select a tree in the scene or a prefab in the Project window, then click.")))
                return;

            bool anyDone = false;
            foreach (Object target in editor.targets)
                if (target is Material m && TreeHeightTool.Apply(m, Selection.gameObjects))
                    anyDone = true;

            if (!anyDone)
                EditorUtility.DisplayDialog("Tree Wind Lit",
                    "Select a tree (scene object or prefab) that uses this material, then click again.", "OK");
        }

        public override void AssignNewShaderToMaterial(Material material, Shader oldShader, Shader newShader)
        {
            base.AssignNewShaderToMaterial(material, oldShader, newShader);
            UpdateKeywords(material);
        }

        static void UpdateKeywords(Material m)
        {
            SetKeyword(m, "_NORMALMAP", HasTex(m, "_BumpMap"));
            SetKeyword(m, "_PARALLAXMAP", HasTex(m, "_ParallaxMap"));
            SetKeyword(m, "_OCCLUSIONMAP", HasTex(m, "_OcclusionMap"));
            SetKeyword(m, "_METALLICSPECGLOSSMAP", HasTex(m, "_MetallicGlossMap"));
            SetKeyword(m, "_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A", Flag(m, "_SmoothnessTextureChannel"));
            SetKeyword(m, "_RECEIVE_SHADOWS_OFF", m.HasProperty("_ReceiveShadows") && !Flag(m, "_ReceiveShadows"));
            SetKeyword(m, "_SPECULARHIGHLIGHTS_OFF", m.HasProperty("_SpecularHighlights") && !Flag(m, "_SpecularHighlights"));
            SetKeyword(m, "_ENVIRONMENTREFLECTIONS_OFF", m.HasProperty("_EnvironmentReflections") && !Flag(m, "_EnvironmentReflections"));

            // Detail maps
            bool detail = HasTex(m, "_DetailAlbedoMap") || HasTex(m, "_DetailNormalMap");
            bool scaled = detail && m.HasProperty("_DetailAlbedoMapScale")
                          && !Mathf.Approximately(m.GetFloat("_DetailAlbedoMapScale"), 1f);
            SetKeyword(m, "_DETAIL_MULX2", detail && !scaled);
            SetKeyword(m, "_DETAIL_SCALED", scaled);

            // Alpha clipping (opaque surface only)
            bool clip = Flag(m, "_AlphaClip");
            SetKeyword(m, "_ALPHATEST_ON", clip);
            m.SetOverrideTag("RenderType", clip ? "TransparentCutout" : "Opaque");
            int q = m.renderQueue;
            if (q == (int)RenderQueue.Geometry || q == (int)RenderQueue.AlphaTest)
                m.renderQueue = clip ? (int)RenderQueue.AlphaTest : (int)RenderQueue.Geometry;

            // Emission
            bool emission = HasTex(m, "_EmissionMap")
                            || (m.HasProperty("_EmissionColor") && m.GetColor("_EmissionColor").maxColorComponent > 0.0001f);
            SetKeyword(m, "_EMISSION", emission);
            if (emission) m.globalIlluminationFlags &= ~MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            else m.globalIlluminationFlags |= MaterialGlobalIlluminationFlags.EmissiveIsBlack;
        }

        static bool HasTex(Material m, string name) => m.HasProperty(name) && m.GetTexture(name) != null;

        static bool Flag(Material m, string name) => m.HasProperty(name) && m.GetFloat(name) > 0.5f;

        static void SetKeyword(Material m, string keyword, bool on)
        {
            if (m.IsKeywordEnabled(keyword) == on) return;
            if (on) m.EnableKeyword(keyword);
            else m.DisableKeyword(keyword);
        }
    }
}