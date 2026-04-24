using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.Network.Http;
using UnityEngine;

namespace Modules.Infrastructure.AssetManagement
{
	// Token: 0x020001AB RID: 427
	public class AssetManager : MonoBehaviour
	{
		// Token: 0x06000A61 RID: 2657 RVA: 0x00004450 File Offset: 0x00002650
		public void Initialize(HttpProxy httpProxy)
		{
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00004452 File Offset: 0x00002652
		private List<string> GetBundlesInPath(string path)
		{
			return null;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00004455 File Offset: 0x00002655
		private List<string> GetAssetsInResources()
		{
			return null;
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00004458 File Offset: 0x00002658
		public Task WaitForInitializationAsync()
		{
			return null;
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0000445B File Offset: 0x0000265B
		private bool IsInitialized()
		{
			return false;
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0000445E File Offset: 0x0000265E
		public void RequestDownload(string id, int priority = 10000000)
		{
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00004460 File Offset: 0x00002660
		public void RequestLoad(string id, int priority = 10000000, bool immediate = false)
		{
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00004462 File Offset: 0x00002662
		public void Update()
		{
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00004464 File Offset: 0x00002664
		private void Download(DownloadRequest downloadRequest)
		{
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00004466 File Offset: 0x00002666
		private Task<bool> Download(string id)
		{
			return null;
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00004469 File Offset: 0x00002669
		private void DeleteLowerVersionsOfBundle(string id, int version)
		{
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0000446B File Offset: 0x0000266B
		private bool IsExistInDownloadedRemoteBundleFiles(string id)
		{
			return false;
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0000446E File Offset: 0x0000266E
		public bool IsExistInResources(string id)
		{
			return false;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x00004471 File Offset: 0x00002671
		public bool IsRemoteBundle(string id)
		{
			return false;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00004474 File Offset: 0x00002674
		private Task<byte[]> GetBundleAsync(string id, string bundleName)
		{
			return null;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00004477 File Offset: 0x00002677
		public bool IsDownloaded(string id)
		{
			return false;
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0000447A File Offset: 0x0000267A
		public bool IsLoaded(string id)
		{
			return false;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0000447D File Offset: 0x0000267D
		public GameObject GetLoadedPrefab(string id)
		{
			return null;
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00004480 File Offset: 0x00002680
		private bool IsLoadRequested(string id)
		{
			return false;
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00004483 File Offset: 0x00002683
		private void LoadAssetAsync(LoadRequest loadRequest)
		{
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00004485 File Offset: 0x00002685
		private void LoadAsset(LoadRequest loadRequest)
		{
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00004487 File Offset: 0x00002687
		private Task<AssetBundle> LoadAssetBundleAsync(string path)
		{
			return null;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0000448A File Offset: 0x0000268A
		private Task<T> LoadAssetFromAssetBundleAsync<T>(AssetBundle bundle, string assetName) where T : UnityEngine.Object
		{
			return null;
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00028084 File Offset: 0x00026284
		private T LoadAssetFromAssetBundle<T>(AssetBundle bundle, string assetName) where T : UnityEngine.Object
		{
			return default(T);
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0000448D File Offset: 0x0000268D
		private void LoadAssetFromResources(LoadRequest loadRequest)
		{
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0000448F File Offset: 0x0000268F
		private void LoadAssetFromResourcesAsync(LoadRequest loadRequest)
		{
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00004491 File Offset: 0x00002691
		private Task<GameObject> LoadResourcesAsync(string id)
		{
			return null;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00004494 File Offset: 0x00002694
		public Task AwaitLoad(string id)
		{
			return null;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x00004497 File Offset: 0x00002697
		public GameObject Instantiate(string id)
		{
			return null;
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0000449A File Offset: 0x0000269A
		public void Recycle(string id, GameObject instantiatedGameObject)
		{
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x0000449C File Offset: 0x0000269C
		public void ClearBundles()
		{
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0000449E File Offset: 0x0000269E
		private string GetPlatformFolder()
		{
			return null;
		}

		// Token: 0x04000586 RID: 1414
		[SerializeField]
		private AssetBundleVersions _remoteAssetBundleVersions;

		// Token: 0x04000587 RID: 1415
		private string _remoteAssetBundlePath;

		// Token: 0x04000588 RID: 1416
		private const int ConcurrentDownloadLimit = 3;

		// Token: 0x04000589 RID: 1417
		private List<DownloadRequest> _downloadRequestsById;

		// Token: 0x0400058A RID: 1418
		private List<LoadRequest> _loadRequestsById;

		// Token: 0x0400058B RID: 1419
		private Dictionary<string, List<GameObject>> _instantiatedObjectPool;

		// Token: 0x0400058C RID: 1420
		private List<string> _persistentBundles;

		// Token: 0x0400058D RID: 1421
		private List<string> _resourcesAssets;

		// Token: 0x0400058E RID: 1422
		private Task _initializeTask;

		// Token: 0x0400058F RID: 1423
		private int _downloadingAssetCount;

		// Token: 0x04000590 RID: 1424
		private HttpProxy _httpProxy;
	}
}
