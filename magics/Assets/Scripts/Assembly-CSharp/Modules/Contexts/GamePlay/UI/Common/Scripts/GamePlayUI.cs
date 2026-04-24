using System;
using System.Collections.Generic;
using DG.Tweening;
using Modules.Contexts.GamePlay.Boosters.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.Tutorial.Scripts;
using Modules.Contexts.GamePlay.UI.InLevelSettings.Scripts;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x0200031F RID: 799
	public class GamePlayUI : UIRoot, IInitializable
	{
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x0000581F File Offset: 0x00003A1F
		public InLevelTextView InLevelTextView
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000F10 RID: 3856 RVA: 0x00005822 File Offset: 0x00003A22
		public InLevelSettingsController InLevelSettingsController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x00005825 File Offset: 0x00003A25
		public DailyInLevelTimer DailyInLevelTimer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x00005828 File Offset: 0x00003A28
		public InLevelBackgroundController InLevelBackgroundController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x0000582B File Offset: 0x00003A2B
		public override void Awake()
		{
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x0000582D File Offset: 0x00003A2D
		public override void Initialize()
		{
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x0000582F File Offset: 0x00003A2F
		public void SetSpritesByDifficulty(LevelDifficultyType difficultyType)
		{
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x00005831 File Offset: 0x00003A31
		public override void Dispose()
		{
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00005833 File Offset: 0x00003A33
		public void OnEnable()
		{
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x00005835 File Offset: 0x00003A35
		public void SetHapticUrl(string url)
		{
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00005837 File Offset: 0x00003A37
		public override void Show()
		{
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00005839 File Offset: 0x00003A39
		public override void Hide()
		{
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x0000583B File Offset: 0x00003A3B
		public Tween PlayWandAnimation(Vector3 hitPosition, Action revealAction)
		{
			return null;
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x0000583E File Offset: 0x00003A3E
		public void PlayFingerSpawnAndClickAnimation(Vector3 inLevelPosition)
		{
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00005840 File Offset: 0x00003A40
		public void HideFinger()
		{
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x00005842 File Offset: 0x00003A42
		public void OnDestroy()
		{
		}

		// Token: 0x04000824 RID: 2084
		[SerializeField]
		private TextMeshPro _hapticName;

		// Token: 0x04000825 RID: 2085
		[SerializeField]
		private LevelTextAnimationHandler _levelTextParent;

		// Token: 0x04000826 RID: 2086
		[SerializeField]
		private BoosterButtonAnimationHandler _boostersParent;

		// Token: 0x04000827 RID: 2087
		[SerializeField]
		private InLevelTextView _inLevelTextView;

		// Token: 0x04000828 RID: 2088
		[SerializeField]
		private InLevelBackgroundController _inLevelBackgroundController;

		// Token: 0x04000829 RID: 2089
		[SerializeField]
		private DailyInLevelTimer _dailInLevelTimer;

		// Token: 0x0400082A RID: 2090
		[SerializeField]
		private FingerView _fingerView;

		// Token: 0x0400082B RID: 2091
		[SerializeField]
		private WandView _wandView;

		// Token: 0x0400082C RID: 2092
		[SerializeField]
		private InLevelSettingsController _inLevelSettingsController;

		// Token: 0x0400082D RID: 2093
		[SerializeField]
		private List<SpriteSetterByDifficultyType> _spriteSetters;

		// Token: 0x0400082E RID: 2094
		private LevelStats _levelStats;
	}
}
