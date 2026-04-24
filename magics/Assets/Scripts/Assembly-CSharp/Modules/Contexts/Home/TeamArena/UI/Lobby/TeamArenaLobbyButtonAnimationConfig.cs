using System;
using UnityEngine;

namespace Modules.Contexts.Home.TeamArena.UI.Lobby
{
	// Token: 0x02000612 RID: 1554
	[CreateAssetMenu(fileName = "TeamArenaLobbyButtonAnimationConfig", menuName = "Configs/TeamArenaLobbyButtonAnimationConfig", order = 1)]
	public class TeamArenaLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x04001A73 RID: 6771
		public float CollectedKeyCountFadeInDuration;

		// Token: 0x04001A74 RID: 6772
		public float CollectedKeyCountFadeOutDuration;

		// Token: 0x04001A75 RID: 6773
		public float CollectedKeyCountDisableDuration;

		// Token: 0x04001A76 RID: 6774
		public float CollectedKeyCountMoveAmount;

		// Token: 0x04001A77 RID: 6775
		public AnimationCurve CollectedKeyCountMoveCurve;

		// Token: 0x04001A78 RID: 6776
		public AnimationCurve CollectedKeyCountFadeOutCurve;
	}
}
