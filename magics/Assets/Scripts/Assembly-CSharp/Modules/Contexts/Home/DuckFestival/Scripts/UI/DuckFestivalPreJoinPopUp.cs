using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI
{
	// Token: 0x02000A2A RID: 2602
	public class DuckFestivalPreJoinPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060057FD RID: 22525 RVA: 0x0001CC2A File Offset: 0x0001AE2A
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060057FE RID: 22526 RVA: 0x0001CC2C File Offset: 0x0001AE2C
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060057FF RID: 22527 RVA: 0x0001CC2F File Offset: 0x0001AE2F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005800 RID: 22528 RVA: 0x0001CC32 File Offset: 0x0001AE32
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04003256 RID: 12886
		[SerializeField]
		private Timer _timer;

		// Token: 0x04003257 RID: 12887
		[SerializeField]
		private TextMeshPro _descriptionText;

		// Token: 0x04003258 RID: 12888
		[SerializeField]
		private DuckFestivalProgressView _duckFestivalProgressView;

		// Token: 0x04003259 RID: 12889
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x0400325A RID: 12890
		private DuckFestivalService _duckFestivalService;
	}
}
