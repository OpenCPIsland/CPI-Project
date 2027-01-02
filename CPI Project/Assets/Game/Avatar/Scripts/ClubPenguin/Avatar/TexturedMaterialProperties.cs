using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Avatar
{
	[AutoStaticsCleanup]
	public abstract partial class TexturedMaterialProperties : BaseMaterialProperties
	{
		private static Material bakeMaterial;

		protected static Material GetBakeMaterial(Shader shader)
		{
			if (!bakeMaterial)
			{
				bakeMaterial = new Material(shader);
			}
			else
			{
				bakeMaterial.shader = shader;
			}
			bakeMaterial.enableInstancing = !MixAvatar.GraphicsMemory.IsLow;
			return bakeMaterial;
		}

		public abstract Vector2 GetTextureSize();

		public abstract Texture GetMaskTexture();

		public abstract Material GetMaterial(bool baking);

		public abstract void ResetMaterial(Material mat);
	}
}
