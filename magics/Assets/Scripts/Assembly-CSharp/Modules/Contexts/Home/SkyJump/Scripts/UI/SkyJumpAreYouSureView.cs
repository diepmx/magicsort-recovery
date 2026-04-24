using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006C0 RID: 1728
	public class SkyJumpAreYouSureView : AreYouSureContainer
	{
		// Token: 0x0600362A RID: 13866 RVA: 0x0001216A File Offset: 0x0001036A
		public override void Initialize()
		{
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x0001216C File Offset: 0x0001036C
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x0001216F File Offset: 0x0001036F
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x00012172 File Offset: 0x00010372
		private void SetStickerRankText()
		{
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x00012174 File Offset: 0x00010374
		public override void Hide()
		{
		}

		// Token: 0x04001E5A RID: 7770
		[SerializeField]
		private SkyJumpAreYouSureAnimationView _animationView;

		// Token: 0x04001E5B RID: 7771
		[SerializeField]
		private TextMeshPro _totalRankText;

		// Token: 0x04001E5C RID: 7772
		private SkyJumpService _skyJumpService;
	}
}
