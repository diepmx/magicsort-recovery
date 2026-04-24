using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.RemoteAsset
{
	// Token: 0x020001A4 RID: 420
	public class RemoteSpineReference : RemoteAssetReferenceBase
	{
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000043F5 File Offset: 0x000025F5
		public SpineMaterialTextureEntry[] MaterialEntries
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x000043F8 File Offset: 0x000025F8
		public bool TryApplyTextures(RemoteBundleReferenceHolder bundleHolder)
		{
			return false;
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x000043FB File Offset: 0x000025FB
		private static Sprite FindSpriteInBundle(RemoteBundleReferenceHolder holder, string textureId)
		{
			return null;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x000043FE File Offset: 0x000025FE
		public void ClearMaterialTextures()
		{
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00004400 File Offset: 0x00002600
		public bool IsValid()
		{
			return false;
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00004403 File Offset: 0x00002603
		public void SetMaterialEntries(SpineMaterialTextureEntry[] entries)
		{
		}

		// Token: 0x04000571 RID: 1393
		[SerializeField]
		private SpineMaterialTextureEntry[] _materialEntries;
	}
}
