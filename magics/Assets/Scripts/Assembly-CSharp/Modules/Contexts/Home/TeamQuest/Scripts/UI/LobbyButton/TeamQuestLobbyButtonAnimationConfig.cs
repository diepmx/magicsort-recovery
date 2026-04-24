using System;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI.LobbyButton
{
	// Token: 0x020005C8 RID: 1480
	[CreateAssetMenu(fileName = "TeamQuestLobbyButtonAnimationConfig", menuName = "Configs/TeamQuestLobbyButtonAnimationConfig", order = 1)]
	public class TeamQuestLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06002CD6 RID: 11478 RVA: 0x0000EE3D File Offset: 0x0000D03D
		public float DelayBetweenKeys
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x040018DF RID: 6367
		[SerializeField]
		private float _circleProgressBarAnimationDuration;

		// Token: 0x040018E0 RID: 6368
		[SerializeField]
		private AnimationCurve _circleProgressBarAnimationCurve;

		// Token: 0x040018E1 RID: 6369
		[SerializeField]
		private float _circleProgressBarAnimationDelay;

		// Token: 0x040018E2 RID: 6370
		[SerializeField]
		private float _delayBetweenKeys;

		// Token: 0x040018E3 RID: 6371
		public float CollectedKeyCountFadeInDuration;

		// Token: 0x040018E4 RID: 6372
		public float CollectedKeyCountFadeOutDuration;

		// Token: 0x040018E5 RID: 6373
		public float CollectedKeyCountDisableDuration;

		// Token: 0x040018E6 RID: 6374
		public float CollectedKeyCountMoveAmount;

		// Token: 0x040018E7 RID: 6375
		public AnimationCurve CollectedKeyCountMoveCurve;

		// Token: 0x040018E8 RID: 6376
		public AnimationCurve CollectedKeyCountFadeOutCurve;
	}
}
