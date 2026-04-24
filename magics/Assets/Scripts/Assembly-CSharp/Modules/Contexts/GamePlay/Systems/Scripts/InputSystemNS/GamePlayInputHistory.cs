using System;
using System.Collections.Generic;

namespace Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS
{
	// Token: 0x02000330 RID: 816
	public class GamePlayInputHistory
	{
		// Token: 0x06000F73 RID: 3955 RVA: 0x00005968 File Offset: 0x00003B68
		public void AddBottleClick(int bottleId)
		{
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x0000596A File Offset: 0x00003B6A
		public string GetBottleClickHistoryShorten()
		{
			return null;
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x0000596D File Offset: 0x00003B6D
		public void AddFalseClick()
		{
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x0000596F File Offset: 0x00003B6F
		public int GetFalseClickCount()
		{
			return 0;
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x00005972 File Offset: 0x00003B72
		public void ClearHistory()
		{
		}

		// Token: 0x04000879 RID: 2169
		private int _falseClickCount;

		// Token: 0x0400087A RID: 2170
		private List<int> _bottleClickHistory;
	}
}
