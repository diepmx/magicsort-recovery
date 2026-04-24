using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace I2.Loc
{
	// Token: 0x02000C70 RID: 3184
	public class ResourceManager : MonoBehaviour
	{
		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x06006FFF RID: 28671 RVA: 0x00023BAA File Offset: 0x00021DAA
		public static ResourceManager pInstance
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007000 RID: 28672 RVA: 0x00023BAD File Offset: 0x00021DAD
		public static void MyOnLevelWasLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		// Token: 0x06007001 RID: 28673 RVA: 0x0002B14C File Offset: 0x0002934C
		public T GetAsset<T>(string Name) where T : UnityEngine.Object
		{
			return default(T);
		}

		// Token: 0x06007002 RID: 28674 RVA: 0x00023BAF File Offset: 0x00021DAF
		private UnityEngine.Object FindAsset(string Name)
		{
			return null;
		}

		// Token: 0x06007003 RID: 28675 RVA: 0x00023BB2 File Offset: 0x00021DB2
		public bool HasAsset(UnityEngine.Object Obj)
		{
			return false;
		}

		// Token: 0x06007004 RID: 28676 RVA: 0x0002B164 File Offset: 0x00029364
		public T LoadFromResources<T>(string Path) where T : UnityEngine.Object
		{
			return default(T);
		}

		// Token: 0x06007005 RID: 28677 RVA: 0x0002B17C File Offset: 0x0002937C
		public T LoadFromBundle<T>(string path) where T : UnityEngine.Object
		{
			return default(T);
		}

		// Token: 0x06007006 RID: 28678 RVA: 0x00023BB5 File Offset: 0x00021DB5
		public void CleanResourceCache(bool unloadResources = false)
		{
		}

		// Token: 0x04003FA8 RID: 16296
		private static ResourceManager mInstance;

		// Token: 0x04003FA9 RID: 16297
		public List<IResourceManager_Bundles> mBundleManagers;

		// Token: 0x04003FAA RID: 16298
		public UnityEngine.Object[] Assets;

		// Token: 0x04003FAB RID: 16299
		private readonly Dictionary<string, UnityEngine.Object> mResourcesCache;
	}
}
