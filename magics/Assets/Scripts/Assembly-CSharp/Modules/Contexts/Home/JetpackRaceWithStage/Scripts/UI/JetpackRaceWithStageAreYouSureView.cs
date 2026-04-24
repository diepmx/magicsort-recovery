using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x02000990 RID: 2448
	public class JetpackRaceWithStageAreYouSureView : AreYouSureContainer
	{
		// Token: 0x06005220 RID: 21024 RVA: 0x0001ACF4 File Offset: 0x00018EF4
		public override void Initialize()
		{
		}

		// Token: 0x06005221 RID: 21025 RVA: 0x0001ACF6 File Offset: 0x00018EF6
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06005222 RID: 21026 RVA: 0x0001ACF9 File Offset: 0x00018EF9
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x06005223 RID: 21027 RVA: 0x0001ACFC File Offset: 0x00018EFC
		private void SetStickerRankText()
		{
		}

		// Token: 0x06005224 RID: 21028 RVA: 0x0001ACFE File Offset: 0x00018EFE
		public override void Hide()
		{
		}

		// Token: 0x04002F21 RID: 12065
		[SerializeField]
		private JetpackRaceWithStageAreYouSureAnimationView _animationView;

		// Token: 0x04002F22 RID: 12066
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x04002F23 RID: 12067
		[SerializeField]
		private TextMeshPro _totalRankText;

		// Token: 0x04002F24 RID: 12068
		private JetpackRaceWithStageService _jetpackRaceWithStageService;
	}
}
