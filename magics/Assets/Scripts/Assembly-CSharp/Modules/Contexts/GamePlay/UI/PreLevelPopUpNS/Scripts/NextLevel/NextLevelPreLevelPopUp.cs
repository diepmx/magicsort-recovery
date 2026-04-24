using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.PreLevelPopUpNS.Scripts.NextLevel
{
	// Token: 0x020002E2 RID: 738
	public class NextLevelPreLevelPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06000D7A RID: 3450 RVA: 0x000052C1 File Offset: 0x000034C1
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x000052C3 File Offset: 0x000034C3
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x000052C6 File Offset: 0x000034C6
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x000052C9 File Offset: 0x000034C9
		public GameObject GetGameObject()
		{
			return null;
		}
	}
}
