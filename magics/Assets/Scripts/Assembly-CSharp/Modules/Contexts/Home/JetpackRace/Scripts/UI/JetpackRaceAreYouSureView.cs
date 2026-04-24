using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009C0 RID: 2496
	public class JetpackRaceAreYouSureView : AreYouSureContainer
	{
		// Token: 0x06005454 RID: 21588 RVA: 0x0001B935 File Offset: 0x00019B35
		public override void Initialize()
		{
		}

		// Token: 0x06005455 RID: 21589 RVA: 0x0001B937 File Offset: 0x00019B37
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06005456 RID: 21590 RVA: 0x0001B93A File Offset: 0x00019B3A
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x06005457 RID: 21591 RVA: 0x0001B93D File Offset: 0x00019B3D
		private void SetStickerRankText()
		{
		}

		// Token: 0x06005458 RID: 21592 RVA: 0x0001B93F File Offset: 0x00019B3F
		public override void Hide()
		{
		}

		// Token: 0x04003058 RID: 12376
		[SerializeField]
		private JetpackRaceWithStageAreYouSureAnimationView _animationView;

		// Token: 0x04003059 RID: 12377
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x0400305A RID: 12378
		[SerializeField]
		private TextMeshPro _totalRankText;

		// Token: 0x0400305B RID: 12379
		private JetpackRaceService _jetpackRaceService;
	}
}
