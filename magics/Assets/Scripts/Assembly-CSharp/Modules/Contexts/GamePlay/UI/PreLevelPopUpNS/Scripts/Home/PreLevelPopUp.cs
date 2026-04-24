using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.PreLevelPopUpNS.Scripts.Home
{
	// Token: 0x020002E4 RID: 740
	public class PreLevelPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06000D84 RID: 3460 RVA: 0x000052E7 File Offset: 0x000034E7
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x000052E9 File Offset: 0x000034E9
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x000052EC File Offset: 0x000034EC
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x000052EF File Offset: 0x000034EF
		public GameObject GetGameObject()
		{
			return null;
		}
	}
}
