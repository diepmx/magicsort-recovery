using System;
using Modules.Contexts.GamePlay.Loop.Scripts.Regular;

namespace Modules.Contexts.GamePlay.Systems.Scripts.TimeNS
{
	// Token: 0x0200032F RID: 815
	public class LevelTimeTracker
	{
		// Token: 0x06000F6D RID: 3949 RVA: 0x00005953 File Offset: 0x00003B53
		public void OnLevelStart()
		{
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00005955 File Offset: 0x00003B55
		private void RegisterMove()
		{
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00005957 File Offset: 0x00003B57
		public void SendLevelDurationEvent(int finishStatus, GamePlayStateType gamePlayStateType)
		{
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x000282F4 File Offset: 0x000264F4
		private LevelEndType GetLevelEndType(GamePlayStateType gamePlayStateType)
		{
			return LevelEndType.None;
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x00005959 File Offset: 0x00003B59
		private float GetAverageMoveDuration()
		{
			return 0f;
		}

		// Token: 0x04000874 RID: 2164
		private DateTime _levelStartTime;

		// Token: 0x04000875 RID: 2165
		private DateTime _levelEndTime;

		// Token: 0x04000876 RID: 2166
		private bool _hasMadeFirstMove;

		// Token: 0x04000877 RID: 2167
		private float _firstMoveDuration;

		// Token: 0x04000878 RID: 2168
		private int _moveCount;
	}
}
