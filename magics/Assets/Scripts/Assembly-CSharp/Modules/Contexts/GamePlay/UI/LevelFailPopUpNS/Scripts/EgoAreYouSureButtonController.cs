using System;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts
{
	// Token: 0x020002F7 RID: 759
	public class EgoAreYouSureButtonController : EndGameOfferButtonController
	{
		// Token: 0x06000DE9 RID: 3561 RVA: 0x00005486 File Offset: 0x00003686
		public override void Initialize()
		{
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x00005488 File Offset: 0x00003688
		private void HandleRewardedAb()
		{
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0000548A File Offset: 0x0000368A
		protected override void RegisterButtons()
		{
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0000548C File Offset: 0x0000368C
		protected override void UnregisterButtons()
		{
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0000548E File Offset: 0x0000368E
		private void CloseButtonOnOnSelectSuccessEvent()
		{
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x00005490 File Offset: 0x00003690
		private void PlayOnButtonOnOnPlayOnUsed()
		{
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x00005492 File Offset: 0x00003692
		private bool IsRewardedButtonEnabled()
		{
			return false;
		}

		// Token: 0x040006FA RID: 1786
		[SerializeField]
		private GameObject _playButtonContainer;

		// Token: 0x040006FB RID: 1787
		[SerializeField]
		private GameObject _playOnWithRewardedButtonContainer;

		// Token: 0x040006FC RID: 1788
		[SerializeField]
		private PlayOnButton _playOnButton;

		// Token: 0x040006FD RID: 1789
		[SerializeField]
		private PlayOnButton _playOnButtonWithAb;

		// Token: 0x040006FE RID: 1790
		[SerializeField]
		private PlayOnWithRewardedButton _playOnWithRewardedButton;

		// Token: 0x040006FF RID: 1791
		[SerializeField]
		private Button _closeButton;
	}
}
