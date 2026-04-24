using System;
using Modules.Contexts.GamePlay.Levels.Scripts.Difficulty;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts
{
	// Token: 0x020002F1 RID: 753
	public class LevelWinPopUpView : MonoBehaviour
	{
		// Token: 0x06000DC5 RID: 3525 RVA: 0x000053FC File Offset: 0x000035FC
		public void Show(LevelWinPopUpArguments levelWinPopUpArguments)
		{
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x000053FE File Offset: 0x000035FE
		private bool ShouldShow2XRewarded()
		{
			return false;
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00005401 File Offset: 0x00003601
		private void SelectDifficultyAssets(int level)
		{
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x00005403 File Offset: 0x00003603
		public void Hide()
		{
		}

		// Token: 0x040006CD RID: 1741
		[SerializeField]
		private LevelWinContinueOrQuitButton _continueButton;

		// Token: 0x040006CE RID: 1742
		[SerializeField]
		private Rewarded2xButton _rewarded2xButton;

		// Token: 0x040006CF RID: 1743
		[SerializeField]
		private DifficultySpriteConfig _difficultySpriteConfig;

		// Token: 0x040006D0 RID: 1744
		[SerializeField]
		private GameObject _hardView;

		// Token: 0x040006D1 RID: 1745
		[SerializeField]
		private GameObject _superHardView;

		// Token: 0x040006D2 RID: 1746
		[SerializeField]
		private SpriteRenderer _backgroundSpriteRenderer;

		// Token: 0x040006D3 RID: 1747
		[SerializeField]
		private SpriteRenderer _backgroundSpriteRenderer2;

		// Token: 0x040006D4 RID: 1748
		[SerializeField]
		private SpriteRenderer _headerBackgroundSpriteRenderer;

		// Token: 0x040006D5 RID: 1749
		[SerializeField]
		private SpriteRenderer _headerBackgroundSpriteRenderer2;

		// Token: 0x040006D6 RID: 1750
		[SerializeField]
		private SpriteRenderer _platform1Renderer;

		// Token: 0x040006D7 RID: 1751
		[SerializeField]
		private SpriteRenderer _platform2Renderer;

		// Token: 0x040006D8 RID: 1752
		[SerializeField]
		private SpriteRenderer _platform3Renderer;

		// Token: 0x040006D9 RID: 1753
		[SerializeField]
		private SpriteRenderer _shineRenderer;

		// Token: 0x040006DA RID: 1754
		[SerializeField]
		private SpriteRenderer _shadowRenderer;

		// Token: 0x040006DB RID: 1755
		[SerializeField]
		private TextMeshPro _headerText;

		// Token: 0x040006DC RID: 1756
		[SerializeField]
		private TextMeshPro _rewardsText;

		// Token: 0x040006DD RID: 1757
		[SerializeField]
		private TextMeshPro _coinText;

		// Token: 0x040006DE RID: 1758
		[SerializeField]
		private TextMeshPro _coinText2;

		// Token: 0x040006DF RID: 1759
		[SerializeField]
		private TextMeshPro _x2Text;

		// Token: 0x040006E0 RID: 1760
		[SerializeField]
		private LevelWinEntranceAnimator _levelWinEntranceAnimator;

		// Token: 0x040006E1 RID: 1761
		private bool _isDaily;

		// Token: 0x040006E2 RID: 1762
		private bool _isHardLevel;

		// Token: 0x040006E3 RID: 1763
		private bool _isSuperHardLevel;
	}
}
