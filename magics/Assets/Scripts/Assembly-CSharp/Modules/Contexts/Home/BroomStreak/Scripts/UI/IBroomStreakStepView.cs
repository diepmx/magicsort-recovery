using System;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B19 RID: 2841
	public interface IBroomStreakStepView : IDisposable
	{
		// Token: 0x060061E4 RID: 25060
		void Initialize(BroomStreakStepViewModel viewModel);

		// Token: 0x060061E5 RID: 25061
		void SetLocalPosition(Vector3 position);

		// Token: 0x060061E6 RID: 25062
		Vector3 GetLocalPosition();

		// Token: 0x060061E7 RID: 25063
		Vector3 GetWorldPosition();

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x060061E8 RID: 25064
		// (set) Token: 0x060061E9 RID: 25065
		bool IsUnlocked { get; set; }

		// Token: 0x060061EA RID: 25066
		void Unlock();

		// Token: 0x060061EB RID: 25067
		void Lock();
	}
}
