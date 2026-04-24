using System;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x0200050E RID: 1294
	public class TowerWinStreakBannerIntermediateStep : MonoBehaviour, ITowerStepView, IDisposable
	{
		// Token: 0x0600268C RID: 9868 RVA: 0x0000D11C File Offset: 0x0000B31C
		public void Dispose()
		{
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x0000D11E File Offset: 0x0000B31E
		public void SetConfig(TowerWinStreakBannerConfig config)
		{
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x0000D120 File Offset: 0x0000B320
		public void Initialize(TowerWinStreakStepViewModel viewModel)
		{
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x0000D122 File Offset: 0x0000B322
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x0000D124 File Offset: 0x0000B324
		public void SetIntermediateSprite(Sprite sprite)
		{
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x000292D4 File Offset: 0x000274D4
		public Vector3 GetLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x000292EC File Offset: 0x000274EC
		public Vector3 GetWorldPosition()
		{
			return default(Vector3);
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06002693 RID: 9875 RVA: 0x0000D126 File Offset: 0x0000B326
		// (set) Token: 0x06002694 RID: 9876 RVA: 0x0000D12E File Offset: 0x0000B32E
		public bool IsUnlocked { get; set; }

		// Token: 0x06002695 RID: 9877 RVA: 0x0000D137 File Offset: 0x0000B337
		public void Unlock()
		{
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x0000D139 File Offset: 0x0000B339
		public void Lock()
		{
		}

		// Token: 0x040014A0 RID: 5280
		[SerializeField]
		private SpriteRenderer _intermediateStepRenderer;

		// Token: 0x040014A1 RID: 5281
		private TowerWinStreakBannerConfig _config;
	}
}
