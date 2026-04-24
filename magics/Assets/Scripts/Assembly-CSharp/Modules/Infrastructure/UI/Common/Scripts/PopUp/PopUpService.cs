using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Infrastructure.AssetManagement;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.UI.Common.Scripts.RemoteAsset;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.PopUp
{
	// Token: 0x02000191 RID: 401
	public class PopUpService : MonoBehaviour, IPopUpService, IService, IInitializable, IDisposable, IHomeIdleInterrupter
	{
		// Token: 0x060009BA RID: 2490 RVA: 0x0000426D File Offset: 0x0000246D
		public void Initialize()
		{
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0000426F File Offset: 0x0000246F
		public void PreloadPopUps()
		{
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00004271 File Offset: 0x00002471
		private void RequestPreloadPopups()
		{
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00004273 File Offset: 0x00002473
		private void PreInstantiatePopups()
		{
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00004275 File Offset: 0x00002475
		private void OpenPopUp(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00004277 File Offset: 0x00002477
		public Task OpenPopupAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0000427A File Offset: 0x0000247A
		public bool IsPopUpOpen(string popUpName)
		{
			return false;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0002800C File Offset: 0x0002620C
		public T GetPopUp<T>()
		{
			return default(T);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0000427D File Offset: 0x0000247D
		private void Scale(GameObject popup, bool forceScaleDisabledObjects)
		{
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0000427F File Offset: 0x0000247F
		private void ClosePopUp()
		{
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00004281 File Offset: 0x00002481
		public Task ClosePopUpAsync()
		{
			return null;
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00004284 File Offset: 0x00002484
		public Task ClosePopupByNameAsync(string closePopupName)
		{
			return null;
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00004287 File Offset: 0x00002487
		private void CloseAllPopUps()
		{
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00004289 File Offset: 0x00002489
		public void Dispose()
		{
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0000428B File Offset: 0x0000248B
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0000428E File Offset: 0x0000248E
		private bool IsPopupReadyToShow(GameObject popUpGameObjectPrefab)
		{
			return false;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00004291 File Offset: 0x00002491
		private bool CheckPopupHasRemoteComponent(GameObject go, out RemoteAssetController controller)
		{
			controller = null;
			return false;
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00004297 File Offset: 0x00002497
		private bool CheckRemoteComponentIsReadyToShow(RemoteAssetController controller)
		{
			return false;
		}

		// Token: 0x04000531 RID: 1329
		[SerializeField]
		private PopUpConfigs _popUpConfigs;

		// Token: 0x04000532 RID: 1330
		private List<IPopUp> _popUps;

		// Token: 0x04000533 RID: 1331
		private List<string> _willPreloadPopUpNames;

		// Token: 0x04000534 RID: 1332
		private Dictionary<string, IPopUp> _persistentPopupsByName;

		// Token: 0x04000535 RID: 1333
		private AssetManager _assetManager;
	}
}
