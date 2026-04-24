using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.PreLevelPopUpNS.Scripts.InLevel
{
	// Token: 0x020002E3 RID: 739
	public class InLevelPreLevelPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06000D7F RID: 3455 RVA: 0x000052D4 File Offset: 0x000034D4
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x000052D6 File Offset: 0x000034D6
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x000052D9 File Offset: 0x000034D9
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x000052DC File Offset: 0x000034DC
		public GameObject GetGameObject()
		{
			return null;
		}
	}
}
