using System;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B0D RID: 2829
	public class BroomStreakIntermediateStepView : MonoBehaviour, IBroomStreakStepView, IDisposable
	{
		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x06006157 RID: 24919 RVA: 0x0001FCB6 File Offset: 0x0001DEB6
		// (set) Token: 0x06006158 RID: 24920 RVA: 0x0001FCBE File Offset: 0x0001DEBE
		public bool IsUnlocked { get; set; }

		// Token: 0x06006159 RID: 24921 RVA: 0x0001FCC7 File Offset: 0x0001DEC7
		public void Unlock()
		{
		}

		// Token: 0x0600615A RID: 24922 RVA: 0x0001FCC9 File Offset: 0x0001DEC9
		public void Lock()
		{
		}

		// Token: 0x0600615B RID: 24923 RVA: 0x0001FCCB File Offset: 0x0001DECB
		public void Initialize(BroomStreakStepViewModel viewModel)
		{
		}

		// Token: 0x0600615C RID: 24924 RVA: 0x0001FCCD File Offset: 0x0001DECD
		public void SetIntermediateStepImage(bool isClaimed)
		{
		}

		// Token: 0x0600615D RID: 24925 RVA: 0x0001FCCF File Offset: 0x0001DECF
		public void SetLocalPosition(Vector3 position)
		{
		}

		// Token: 0x0600615E RID: 24926 RVA: 0x0002A87C File Offset: 0x00028A7C
		public Vector3 GetLocalPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600615F RID: 24927 RVA: 0x0002A894 File Offset: 0x00028A94
		public Vector3 GetWorldPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06006160 RID: 24928 RVA: 0x0001FCD1 File Offset: 0x0001DED1
		public void Dispose()
		{
		}

		// Token: 0x04003831 RID: 14385
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04003832 RID: 14386
		[SerializeField]
		private BroomStreakAnimationsConfig _broomStreakAnimationsConfig;
	}
}
