using System;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.RefillPopUpNs.Scripts
{
	// Token: 0x020002DB RID: 731
	public class FreeLivesButton : MonoBehaviour
	{
		// Token: 0x06000D49 RID: 3401 RVA: 0x0000522F File Offset: 0x0000342F
		private void Awake()
		{
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x00005231 File Offset: 0x00003431
		private void OnDestroy()
		{
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x00005233 File Offset: 0x00003433
		private void OnFreeLivesButtonSelected()
		{
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x00005235 File Offset: 0x00003435
		public void Show()
		{
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x00005237 File Offset: 0x00003437
		public void Hide()
		{
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00005239 File Offset: 0x00003439
		private void OnLifeClaimed(string messageId, string userId)
		{
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0000523B File Offset: 0x0000343B
		private void SetCountText()
		{
		}

		// Token: 0x0400065C RID: 1628
		[SerializeField]
		private TMP_Text _countText;

		// Token: 0x0400065D RID: 1629
		[SerializeField]
		private Button _freeLivesButton;

		// Token: 0x0400065E RID: 1630
		[SerializeField]
		private GameObject _countContainer;

		// Token: 0x0400065F RID: 1631
		private TeamsService _teamsService;

		// Token: 0x04000660 RID: 1632
		private IPopUpService _popUpService;
	}
}
