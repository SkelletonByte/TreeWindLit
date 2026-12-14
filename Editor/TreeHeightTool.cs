// Place this file inside an "Editor" folder.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace TreeWindLit
{
   /// <summary>
   /// Editor-only tool. Measures the height of the selected tree(s) and writes
   /// "Tree Height" and "Height Offset" into the materials that use the Tree Wind Lit shader.
   /// Nothing is calculated at runtime.
   /// </summary>
   public static class TreeHeightTool
   {
      const string ShaderName = "Tree Wind Lit/URP Lit Wind";

      [MenuItem("Tools/Tree Wind Lit/Set Tree Height From Selection")]
      static void SetFromSelection()
      {
         GameObject[] roots = Selection.gameObjects;
         if (roots.Length == 0)
         {
            EditorUtility.DisplayDialog("Tree Wind Lit",
                "Select a tree in the scene or a prefab in the Project window first.", "OK");
            return;
         }

         var materials = new HashSet<Material>();
         foreach (GameObject go in roots)
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
               foreach (Material m in r.sharedMaterials)
                  if (m != null && m.shader != null && m.shader.name == ShaderName)
                     materials.Add(m);

         int done = 0;
         foreach (Material m in materials)
            if (Apply(m, roots)) done++;

         if (done == 0)
            EditorUtility.DisplayDialog("Tree Wind Lit",
                "No materials with the shader \"" + ShaderName + "\" were found on the selection.", "OK");
         else
            Debug.Log("Tree Wind Lit: updated " + done + " material(s).");
      }

      /// <summary>Measures the roots and writes the values into the material.</summary>
      public static bool Apply(Material material, IEnumerable<GameObject> roots)
      {
         if (!Measure(material, roots, out float height, out float offset)) return false;

         Undo.RecordObject(material, "Set Tree Wind Height");
         material.SetFloat("_TreeHeight", height);
         material.SetFloat("_HeightOffset", offset);
         EditorUtility.SetDirty(material);
         return true;
      }

      /// <summary>
      /// Height is measured along world Y relative to each object's pivot and divided by its scale,
      /// exactly like the shader does, so it does not depend on the mesh axis orientation.
      /// </summary>
      public static bool Measure(Material material, IEnumerable<GameObject> roots, out float height, out float offset)
      {
         float minY = float.MaxValue;
         float maxY = float.MinValue;

         foreach (GameObject root in roots)
         {
            foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
            {
               if (!UsesMaterial(r, material)) continue;

               Mesh mesh = GetMesh(r);
               if (mesh == null) continue;

               Transform t = r.transform;
               float scale = Mathf.Max(Mathf.Abs(t.lossyScale.x), 0.0001f);
               float originY = t.position.y;
               Matrix4x4 localToWorld = t.localToWorldMatrix;
               Bounds b = mesh.bounds;

               for (int i = 0; i < 8; i++)
               {
                  Vector3 corner = b.center + new Vector3(
                      (i & 1) == 0 ? -b.extents.x : b.extents.x,
                      (i & 2) == 0 ? -b.extents.y : b.extents.y,
                      (i & 4) == 0 ? -b.extents.z : b.extents.z);

                  float y = (localToWorld.MultiplyPoint3x4(corner).y - originY) / scale;
                  if (y < minY) minY = y;
                  if (y > maxY) maxY = y;
               }
            }
         }

         if (minY > maxY)
         {
            height = 0f;
            offset = 0f;
            return false;
         }

         height = Mathf.Round((maxY - minY) * 100f) / 100f;
         offset = Mathf.Round(minY * 100f) / 100f;
         return true;
      }

      static bool UsesMaterial(Renderer r, Material material)
      {
         foreach (Material m in r.sharedMaterials)
            if (m == material) return true;
         return false;
      }

      static Mesh GetMesh(Renderer r)
      {
         if (r is SkinnedMeshRenderer smr) return smr.sharedMesh;
         var filter = r.GetComponent<MeshFilter>();
         return filter != null ? filter.sharedMesh : null;
      }
   }
}