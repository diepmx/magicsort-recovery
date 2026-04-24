using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.RemoteAsset
{
	// Token: 0x0200019F RID: 415
	public class RemoteAssetController : MonoBehaviour
	{
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x000043AC File Offset: 0x000025AC
		public RemoteSpriteReference[] References
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x000043AF File Offset: 0x000025AF
		public RemoteSpineReference[] SpineReferences
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x000043B2 File Offset: 0x000025B2
		public string BundleId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x000043B5 File Offset: 0x000025B5
		public bool HasSpineReferences
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x000043B8 File Offset: 0x000025B8
		public bool ApplyRemoteAssets()
		{
			return false;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x000043BB File Offset: 0x000025BB
		private void ApplySpineTexturesFromPrefab(RemoteBundleReferenceHolder bundleHolder)
		{
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x000043BD File Offset: 0x000025BD
		private void ApplySpritesFromPrefab(RemoteBundleReferenceHolder bundle)
		{
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x000043BF File Offset: 0x000025BF
		private void OnValidate()
		{
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x000043C1 File Offset: 0x000025C1
		public void SetReferences(RemoteSpriteReference[] slots)
		{
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x000043C3 File Offset: 0x000025C3
		public void SetSpineReferences(RemoteSpineReference[] slots)
		{
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x000043C5 File Offset: 0x000025C5
		public bool AreReferencesValid()
		{
			return false;
		}

		// Token: 0x04000569 RID: 1385
		[SerializeField]
		private string _bundleId;

		// Token: 0x0400056A RID: 1386
		[SerializeField]
		private RemoteSpriteReference[] _references;

		// Token: 0x0400056B RID: 1387
		[SerializeField]
		private RemoteSpineReference[] _spineReferences;
	}
}
