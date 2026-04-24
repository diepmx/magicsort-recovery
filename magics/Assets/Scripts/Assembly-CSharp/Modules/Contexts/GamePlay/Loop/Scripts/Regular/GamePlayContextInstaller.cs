using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.MagicBottle.Scripts;
using Modules.Contexts.GamePlay.Snitch.Scripts;
using Modules.Contexts.GamePlay.Tutorial.Scripts;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI.Install;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000362 RID: 866
	public class GamePlayContextInstaller : MonoInstaller
	{
		// Token: 0x060012B4 RID: 4788 RVA: 0x00006BE6 File Offset: 0x00004DE6
		public override void Install()
		{
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00006BE8 File Offset: 0x00004DE8
		public override void OnInstallComplete()
		{
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00006BEA File Offset: 0x00004DEA
		public override void Dispose()
		{
		}

		// Token: 0x04000A23 RID: 2595
		[SerializeField]
		private UIRoot _uiRoot;

		// Token: 0x04000A24 RID: 2596
		[SerializeField]
		private CameraController _cameraController;

		// Token: 0x04000A25 RID: 2597
		[SerializeField]
		private ItemPairs _itemPairs;

		// Token: 0x04000A26 RID: 2598
		[SerializeField]
		private ItemPartPairs _itemPartPairs;

		// Token: 0x04000A27 RID: 2599
		[SerializeField]
		private ColorService _colorService;

		// Token: 0x04000A28 RID: 2600
		[SerializeField]
		private GamePlayUI _gamePlayUI;

		// Token: 0x04000A29 RID: 2601
		[SerializeField]
		private SelectionView _selectionView;

		// Token: 0x04000A2A RID: 2602
		[SerializeField]
		private InLevelTextDisplayer _inLevelTextDisplayer;

		// Token: 0x04000A2B RID: 2603
		[SerializeField]
		private InLevelBackgroundController _inLevelBackgroundController;

		// Token: 0x04000A2C RID: 2604
		[SerializeField]
		private MagicBottleInGameManager _magicBottleInGameInGameManager;

		// Token: 0x04000A2D RID: 2605
		[SerializeField]
		private GameplayConfigs _gameplayConfigs;

		// Token: 0x04000A2E RID: 2606
		[SerializeField]
		private GameplayAssets _gameplayAssets;

		// Token: 0x04000A2F RID: 2607
		[SerializeField]
		private SnitchInGameManager _snitchInGameManager;
	}
}
