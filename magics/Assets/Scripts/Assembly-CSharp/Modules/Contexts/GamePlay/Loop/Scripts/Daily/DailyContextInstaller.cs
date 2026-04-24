using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.Tutorial.Scripts;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI.Install;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Daily
{
	// Token: 0x02000377 RID: 887
	public class DailyContextInstaller : MonoInstaller
	{
		// Token: 0x06001310 RID: 4880 RVA: 0x00006D15 File Offset: 0x00004F15
		public override void Install()
		{
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00006D17 File Offset: 0x00004F17
		public override void OnInstallComplete()
		{
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00006D19 File Offset: 0x00004F19
		public override void Dispose()
		{
		}

		// Token: 0x04000A44 RID: 2628
		[SerializeField]
		private UIRoot _uiRoot;

		// Token: 0x04000A45 RID: 2629
		[SerializeField]
		private CameraController _cameraController;

		// Token: 0x04000A46 RID: 2630
		[SerializeField]
		private ItemPairs _itemPairs;

		// Token: 0x04000A47 RID: 2631
		[SerializeField]
		private ItemPartPairs _itemPartPairs;

		// Token: 0x04000A48 RID: 2632
		[SerializeField]
		private ColorService _colorService;

		// Token: 0x04000A49 RID: 2633
		[SerializeField]
		private GamePlayUI _gamePlayUI;

		// Token: 0x04000A4A RID: 2634
		[SerializeField]
		private SelectionView _selectionView;

		// Token: 0x04000A4B RID: 2635
		[SerializeField]
		private InLevelTextDisplayer _inLevelTextDisplayer;

		// Token: 0x04000A4C RID: 2636
		[SerializeField]
		private InLevelBackgroundController _inLevelBackgroundController;

		// Token: 0x04000A4D RID: 2637
		[SerializeField]
		private GameplayConfigs _gameplayConfigs;

		// Token: 0x04000A4E RID: 2638
		[SerializeField]
		private GameplayAssets _gameplayAssets;
	}
}
