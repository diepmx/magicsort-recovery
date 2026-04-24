using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C31 RID: 3121
	public class RegisterBundlesManager : MonoBehaviour, IResourceManager_Bundles
	{
		// Token: 0x06006DE4 RID: 28132 RVA: 0x000234E4 File Offset: 0x000216E4
		public void OnEnable()
		{
		}

		// Token: 0x06006DE5 RID: 28133 RVA: 0x000234E6 File Offset: 0x000216E6
		public void OnDisable()
		{
		}

		// Token: 0x06006DE6 RID: 28134 RVA: 0x000234E8 File Offset: 0x000216E8
		public virtual UnityEngine.Object LoadFromBundle(string path, Type assetType)
		{
			return null;
		}
	}
}
