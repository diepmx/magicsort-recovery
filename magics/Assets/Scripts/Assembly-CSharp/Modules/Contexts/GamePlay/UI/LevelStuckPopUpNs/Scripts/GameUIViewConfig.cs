using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x02000308 RID: 776
	[CreateAssetMenu(fileName = "GameUIViewConfig", menuName = "Configs/GameUIViewConfig", order = 1)]
	public class GameUIViewConfig : ScriptableObject
	{
		// Token: 0x0400073F RID: 1855
		public Vector3 _tutorialLevelTextDisplayerOffset;

		// Token: 0x04000740 RID: 1856
		public Vector3 _levelTextPosition;

		// Token: 0x04000741 RID: 1857
		public Vector3 _levelTextPositionFor3Row;

		// Token: 0x04000742 RID: 1858
		public Vector3 _levelTextPositionForDaily;

		// Token: 0x04000743 RID: 1859
		public Vector3 _topButtonOffset;

		// Token: 0x04000744 RID: 1860
		public Vector3 _boosterParentLocalPosition;

		// Token: 0x04000745 RID: 1861
		public Vector3 _boosterParentLocalPositionFor3Row;

		// Token: 0x04000746 RID: 1862
		public Vector3 _bottomUIBlockerPosition;

		// Token: 0x04000747 RID: 1863
		public Vector3 _bottomUIBlockerPositionFor3Row;
	}
}
