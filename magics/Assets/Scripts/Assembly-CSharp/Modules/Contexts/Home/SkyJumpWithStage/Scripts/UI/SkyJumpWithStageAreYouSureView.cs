using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000689 RID: 1673
	public class SkyJumpWithStageAreYouSureView : AreYouSureContainer
	{
		// Token: 0x06003350 RID: 13136 RVA: 0x00011105 File Offset: 0x0000F305
		public override void Initialize()
		{
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x00011107 File Offset: 0x0000F307
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x0001110A File Offset: 0x0000F30A
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x0001110D File Offset: 0x0000F30D
		private void SetStickerRankText()
		{
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x0001110F File Offset: 0x0000F30F
		public override void Hide()
		{
		}

		// Token: 0x04001CD1 RID: 7377
		[SerializeField]
		private SkyJumpWithStageAreYouSureAnimationView _animationView;

		// Token: 0x04001CD2 RID: 7378
		[SerializeField]
		private TextMeshPro _totalRankText;

		// Token: 0x04001CD3 RID: 7379
		private SkyJumpWithStageService _SkyJumpWithStageService;
	}
}
