using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.PlayOn.Scripts;
using Modules.Contexts.Home.MagicBottle.Scripts;
using Modules.Contexts.Home.Snitch.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.Levels.Scripts.RegularLevels
{
	// Token: 0x0200039C RID: 924
	public class RegularLevelManager : ILevelManager, IService, IInitializable, IDisposable
	{
		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06001424 RID: 5156 RVA: 0x0002866C File Offset: 0x0002686C
		public LevelState LevelState
		{
			get
			{
				return LevelState.None;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06001425 RID: 5157 RVA: 0x000071B6 File Offset: 0x000053B6
		// (set) Token: 0x06001426 RID: 5158 RVA: 0x000071BE File Offset: 0x000053BE
		public RegularLevel Level { get; private set; }

		// Token: 0x06001427 RID: 5159 RVA: 0x000071C7 File Offset: 0x000053C7
		public RegularLevelManager(AdService adService, ILevelModelService levelModelService, IPlayerService playerService, MagicBottleService magicBottleService, SnitchService snitchService)
		{
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x000071CF File Offset: 0x000053CF
		public void Initialize()
		{
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x000071D1 File Offset: 0x000053D1
		public void StartLevel()
		{
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x000071D3 File Offset: 0x000053D3
		public void PauseLevel()
		{
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x000071D5 File Offset: 0x000053D5
		public void ResumeLevel()
		{
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x000071D7 File Offset: 0x000053D7
		public void StuckLevel(StuckType stuckType)
		{
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x000071D9 File Offset: 0x000053D9
		public void PlayOnLevel(List<PlayOnBehaviourType> behaviours)
		{
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x000071DB File Offset: 0x000053DB
		public void LoseLevel()
		{
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x000071DD File Offset: 0x000053DD
		public void QuitLevel()
		{
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x000071DF File Offset: 0x000053DF
		public void WinLevel()
		{
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x000071E1 File Offset: 0x000053E1
		public ALevel GetLevel()
		{
			return null;
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x000071E4 File Offset: 0x000053E4
		public void TryIntroduceNewBlocker()
		{
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x000071E6 File Offset: 0x000053E6
		public bool HasNewBlockerToIntroduce()
		{
			return false;
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x000071E9 File Offset: 0x000053E9
		public void EndLevel()
		{
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x000071EB File Offset: 0x000053EB
		public void Dispose()
		{
		}

		// Token: 0x04000AD1 RID: 2769
		private readonly ILevelModelService _levelModelService;

		// Token: 0x04000AD2 RID: 2770
		private readonly IPlayerService _playerService;

		// Token: 0x04000AD3 RID: 2771
		private readonly AdService _adService;

		// Token: 0x04000AD4 RID: 2772
		private readonly MagicBottleService _magicBottleService;

		// Token: 0x04000AD5 RID: 2773
		private readonly SnitchService _snitchService;

		// Token: 0x04000AD7 RID: 2775
		private LevelState _levelState;

		// Token: 0x04000AD8 RID: 2776
		private LevelAndLevelConfigModel _levelAndLevelConfigModel;
	}
}
