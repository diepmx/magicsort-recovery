using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Infrastructure.AssetManagement
{
	// Token: 0x020001A8 RID: 424
	[CreateAssetMenu(fileName = "AssetBundleVersions", menuName = "AssetBundle/AssetBundleVersions")]
	public class AssetBundleVersions : ScriptableObject
	{
		// Token: 0x06000A59 RID: 2649 RVA: 0x00004429 File Offset: 0x00002629
		private List<AssetBundleVersionInfo> GetTargetVersionInfo()
		{
			return null;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0000442C File Offset: 0x0000262C
		public AssetBundleVersionInfo GetBundleInfo(string bundleName)
		{
			return null;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0000442F File Offset: 0x0000262F
		public bool HasBundle(string bundleName)
		{
			return false;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00004432 File Offset: 0x00002632
		public int GetBundleVersion(string bundleName)
		{
			return 0;
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00004435 File Offset: 0x00002635
		public string GetBucketFolder(string bundleName)
		{
			return null;
		}

		// Token: 0x04000579 RID: 1401
		public List<AssetBundleVersionInfo> androidVersionInfo;

		// Token: 0x0400057A RID: 1402
		public List<AssetBundleVersionInfo> iosVersionInfo;
	}
}
