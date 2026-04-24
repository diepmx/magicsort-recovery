using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B08 RID: 2824
	public class BroomStreakBannerMainStep : MonoBehaviour, IBroomStreakStepView, IDisposable
	{
		// Token: 0x06006123 RID: 24867 RVA: 0x0001FC16 File Offset: 0x0001DE16
		public void Initialize(BroomStreakStepViewModel viewModel)
		{
		}

		// Token: 0x06006124 RID: 24868 RVA: 0x0001FC18 File Offset: 0x0001DE18
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x06006125 RID: 24869 RVA: 0x0001FC1A File Offset: 0x0001DE1A
		public void SetChestSprite(Sprite sprite)
		{
		}

		// Token: 0x06006126 RID: 24870 RVA: 0x0002A84C File Offset: 0x00028A4C
		public Vector3 GetLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06006127 RID: 24871 RVA: 0x0002A864 File Offset: 0x00028A64
		public Vector3 GetWorldPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06006128 RID: 24872 RVA: 0x0001FC1C File Offset: 0x0001DE1C
		public void SetText(string text)
		{
		}

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06006129 RID: 24873 RVA: 0x0001FC1E File Offset: 0x0001DE1E
		// (set) Token: 0x0600612A RID: 24874 RVA: 0x0001FC26 File Offset: 0x0001DE26
		public bool IsUnlocked { get; set; }

		// Token: 0x0600612B RID: 24875 RVA: 0x0001FC2F File Offset: 0x0001DE2F
		public void Unlock()
		{
		}

		// Token: 0x0600612C RID: 24876 RVA: 0x0001FC31 File Offset: 0x0001DE31
		public void UnlockWithAnimation(ParticleSystem particle)
		{
		}

		// Token: 0x0600612D RID: 24877 RVA: 0x0001FC33 File Offset: 0x0001DE33
		public void Lock()
		{
		}

		// Token: 0x0600612E RID: 24878 RVA: 0x0001FC35 File Offset: 0x0001DE35
		public void Dispose()
		{
		}

		// Token: 0x04003815 RID: 14357
		[SerializeField]
		private BroomStreakBannerConfig _config;

		// Token: 0x04003816 RID: 14358
		[SerializeField]
		private SpriteRenderer _mainStepRenderer;

		// Token: 0x04003817 RID: 14359
		[SerializeField]
		private SpriteRenderer _chestSpriteRenderer;

		// Token: 0x04003818 RID: 14360
		[SerializeField]
		private SpriteRenderer _tickSpriteRenderer;

		// Token: 0x04003819 RID: 14361
		[SerializeField]
		private TextMeshPro _text;

		// Token: 0x0400381A RID: 14362
		[SerializeField]
		private GameObject _checkPointNotReachedGameObject;

		// Token: 0x0400381B RID: 14363
		[SerializeField]
		private GameObject _checkPointReachedGameObject;

		// Token: 0x0400381C RID: 14364
		private Sequence _stepUnlockSequence;

		// Token: 0x0400381D RID: 14365
		private bool _isCheckPoint;
	}
}
