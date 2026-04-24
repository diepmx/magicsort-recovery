using System;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts
{
	// Token: 0x020002EF RID: 751
	public class LevelWinPopUpArguments : PopUpArguments
	{
		// Token: 0x040006BD RID: 1725
		public LevelAndLevelConfigModel LevelAndLevelConfigModel;

		// Token: 0x040006BE RID: 1726
		public bool IsFirstTry;

		// Token: 0x040006BF RID: 1727
		public int EarnedCoinsFromWin;
	}
}
