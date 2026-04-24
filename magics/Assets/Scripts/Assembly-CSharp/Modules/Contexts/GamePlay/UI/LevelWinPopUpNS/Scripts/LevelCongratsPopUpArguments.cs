using System;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts
{
	// Token: 0x020002EA RID: 746
	public class LevelCongratsPopUpArguments : PopUpArguments
	{
		// Token: 0x04000697 RID: 1687
		public LevelAndLevelConfigModel LevelAndLevelConfigModel;

		// Token: 0x04000698 RID: 1688
		public bool IsFirstTry;

		// Token: 0x04000699 RID: 1689
		public int EarnedCoinsFromWin;
	}
}
