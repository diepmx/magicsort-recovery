using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts
{
	// Token: 0x020002FE RID: 766
	public class QuitAreYouSureButtonController : EndGameOfferButtonController
	{
		// Token: 0x06000E16 RID: 3606 RVA: 0x0000552F File Offset: 0x0000372F
		public override void Initialize()
		{
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00005531 File Offset: 0x00003731
		protected override void RegisterButtons()
		{
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x00005533 File Offset: 0x00003733
		protected override void UnregisterButtons()
		{
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00005535 File Offset: 0x00003735
		private void QuitButtonOnOnSelectSuccessEvent()
		{
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x00005537 File Offset: 0x00003737
		private void QuitButtonOnOnSelectFailEvent()
		{
		}

		// Token: 0x04000715 RID: 1813
		[SerializeField]
		private Button _quitButton;

		// Token: 0x04000716 RID: 1814
		[SerializeField]
		private Button _closeButton;
	}
}
