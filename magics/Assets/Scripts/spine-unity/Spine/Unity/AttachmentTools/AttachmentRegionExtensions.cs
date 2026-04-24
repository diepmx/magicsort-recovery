using UnityEngine;

namespace Spine.Unity.AttachmentTools
{
	public static class AttachmentRegionExtensions
	{
		public static RegionAttachment ToRegionAttachment(this Sprite sprite, Material material, float rotation = 0f)
		{
			return null;
		}

		public static RegionAttachment ToRegionAttachment(this Sprite sprite, AtlasPage page, float rotation = 0f)
		{
			return null;
		}

		public static RegionAttachment ToRegionAttachmentPMAClone(this Sprite sprite, Shader shader, TextureFormat textureFormat = TextureFormat.RGBA32, bool mipmaps = false, Material materialPropertySource = null, float rotation = 0f)
		{
			return null;
		}

		public static RegionAttachment ToRegionAttachmentPMAClone(this Sprite sprite, Material materialPropertySource, TextureFormat textureFormat = TextureFormat.RGBA32, bool mipmaps = false, float rotation = 0f)
		{
			return null;
		}

		public static RegionAttachment ToRegionAttachment(this AtlasRegion region, string attachmentName, float scale = 0.01f, float rotation = 0f)
		{
			return null;
		}

		public static void SetScale(this RegionAttachment regionAttachment, Vector2 scale)
		{
		}

		public static void SetScale(this RegionAttachment regionAttachment, float x, float y)
		{
		}

		public static void SetPositionOffset(this RegionAttachment regionAttachment, Vector2 offset)
		{
		}

		public static void SetPositionOffset(this RegionAttachment regionAttachment, float x, float y)
		{
		}

		public static void SetRotation(this RegionAttachment regionAttachment, float rotation)
		{
		}
	}
}
