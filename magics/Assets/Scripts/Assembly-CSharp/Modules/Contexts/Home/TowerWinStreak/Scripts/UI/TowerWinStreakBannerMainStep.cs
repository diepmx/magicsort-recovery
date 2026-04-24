using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x0200050F RID: 1295
	public class TowerWinStreakBannerMainStep : MonoBehaviour, ITowerStepView, IDisposable
	{
		// Token: 0x06002698 RID: 9880 RVA: 0x0000D143 File Offset: 0x0000B343
		public void Initialize(TowerWinStreakStepViewModel viewModel)
		{
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x0000D145 File Offset: 0x0000B345
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x0000D147 File Offset: 0x0000B347
		public void SetChestSprite(Sprite sprite)
		{
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x00029304 File Offset: 0x00027504
		public Vector3 GetLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x0002931C File Offset: 0x0002751C
		public Vector3 GetWorldPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x0000D149 File Offset: 0x0000B349
		public void SetText(string text)
		{
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x0600269E RID: 9886 RVA: 0x0000D14B File Offset: 0x0000B34B
		// (set) Token: 0x0600269F RID: 9887 RVA: 0x0000D153 File Offset: 0x0000B353
		public bool IsUnlocked { get; set; }

		// Token: 0x060026A0 RID: 9888 RVA: 0x0000D15C File Offset: 0x0000B35C
		public void Unlock()
		{
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x0000D15E File Offset: 0x0000B35E
		public void UnlockWithAnimation(ParticleSystem particle)
		{
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x0000D160 File Offset: 0x0000B360
		public void Lock()
		{
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x0000D162 File Offset: 0x0000B362
		public void Dispose()
		{
		}

		// Token: 0x040014A3 RID: 5283
		[SerializeField]
		private TowerWinStreakBannerConfig _config;

		// Token: 0x040014A4 RID: 5284
		[SerializeField]
		private SpriteRenderer _mainStepRenderer;

		// Token: 0x040014A5 RID: 5285
		[SerializeField]
		private SpriteRenderer _chestSpriteRenderer;

		// Token: 0x040014A6 RID: 5286
		[SerializeField]
		private SpriteRenderer _tickSpriteRenderer;

		// Token: 0x040014A7 RID: 5287
		[SerializeField]
		private TextMeshPro _text;

		// Token: 0x040014A8 RID: 5288
		private Sequence _stepUnlockSequence;
	}
}
