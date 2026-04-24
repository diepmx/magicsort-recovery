using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Ice;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x0200031E RID: 798
	public class GameplayConfigService : IService, IInitializable, IDisposable
	{
		// Token: 0x06000F08 RID: 3848 RVA: 0x00005807 File Offset: 0x00003A07
		public GameplayConfigService(GameplayConfigs gameplayConfigs)
		{
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0000580F File Offset: 0x00003A0F
		public void Initialize()
		{
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x00005811 File Offset: 0x00003A11
		public BottleCollectionCameraConfig GetBottleCollectionCameraConfig(bool is3Row, bool isFirstLevels, bool isDaily)
		{
			return null;
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x00005814 File Offset: 0x00003A14
		public GameUIViewConfig GetGameUIViewConfig()
		{
			return null;
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x00005817 File Offset: 0x00003A17
		public FailFlowAnimationConfig GetFailFlowAnimationConfig()
		{
			return null;
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0000581A File Offset: 0x00003A1A
		public IceConfig GetIceConfig()
		{
			return null;
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0000581D File Offset: 0x00003A1D
		public void Dispose()
		{
		}

		// Token: 0x04000822 RID: 2082
		public readonly GameplayConfigs GameplayConfigs;

		// Token: 0x04000823 RID: 2083
		private bool _backgroundAndShelvesEnabled;
	}
}
