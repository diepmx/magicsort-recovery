using System;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B07 RID: 2823
	public class BroomStreakBannerIntermediateStep : MonoBehaviour, IBroomStreakStepView, IDisposable
	{
		// Token: 0x06006117 RID: 24855 RVA: 0x0001FBEF File Offset: 0x0001DDEF
		public void Dispose()
		{
		}

		// Token: 0x06006118 RID: 24856 RVA: 0x0001FBF1 File Offset: 0x0001DDF1
		public void SetConfig(BroomStreakBannerConfig config)
		{
		}

		// Token: 0x06006119 RID: 24857 RVA: 0x0001FBF3 File Offset: 0x0001DDF3
		public void Initialize(BroomStreakStepViewModel viewModel)
		{
		}

		// Token: 0x0600611A RID: 24858 RVA: 0x0001FBF5 File Offset: 0x0001DDF5
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x0600611B RID: 24859 RVA: 0x0001FBF7 File Offset: 0x0001DDF7
		public void SetIntermediateSprite(Sprite sprite)
		{
		}

		// Token: 0x0600611C RID: 24860 RVA: 0x0002A81C File Offset: 0x00028A1C
		public Vector3 GetLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600611D RID: 24861 RVA: 0x0002A834 File Offset: 0x00028A34
		public Vector3 GetWorldPosition()
		{
			return default(Vector3);
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x0600611E RID: 24862 RVA: 0x0001FBF9 File Offset: 0x0001DDF9
		// (set) Token: 0x0600611F RID: 24863 RVA: 0x0001FC01 File Offset: 0x0001DE01
		public bool IsUnlocked { get; set; }

		// Token: 0x06006120 RID: 24864 RVA: 0x0001FC0A File Offset: 0x0001DE0A
		public void Unlock()
		{
		}

		// Token: 0x06006121 RID: 24865 RVA: 0x0001FC0C File Offset: 0x0001DE0C
		public void Lock()
		{
		}

		// Token: 0x04003812 RID: 14354
		[SerializeField]
		private SpriteRenderer _intermediateStepRenderer;

		// Token: 0x04003813 RID: 14355
		private BroomStreakBannerConfig _config;
	}
}
