using System;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000500 RID: 1280
	public interface ITowerStepView : IDisposable
	{
		// Token: 0x060025AB RID: 9643
		void Initialize(TowerWinStreakStepViewModel viewModel);

		// Token: 0x060025AC RID: 9644
		void SetLocalPosition(Vector3 position);

		// Token: 0x060025AD RID: 9645
		Vector3 GetLocalPosition();

		// Token: 0x060025AE RID: 9646
		Vector3 GetWorldPosition();

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x060025AF RID: 9647
		// (set) Token: 0x060025B0 RID: 9648
		bool IsUnlocked { get; set; }

		// Token: 0x060025B1 RID: 9649
		void Unlock();

		// Token: 0x060025B2 RID: 9650
		void Lock();
	}
}
