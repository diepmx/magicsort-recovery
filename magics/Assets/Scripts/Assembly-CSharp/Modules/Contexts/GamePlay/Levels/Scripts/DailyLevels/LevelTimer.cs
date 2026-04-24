using System;
using Modules.Infrastructure.DI;

namespace Modules.Contexts.GamePlay.Levels.Scripts.DailyLevels
{
	// Token: 0x020003B4 RID: 948
	public class LevelTimer : ISecondUpdate
	{
		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x0000761D File Offset: 0x0000581D
		// (set) Token: 0x060014FB RID: 5371 RVA: 0x00007625 File Offset: 0x00005825
		public bool IsActive { get; private set; }

		// Token: 0x060014FC RID: 5372 RVA: 0x0000762E File Offset: 0x0000582E
		public bool IsTimeUp()
		{
			return false;
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x00007631 File Offset: 0x00005831
		public LevelTimer(CustomUpdater customUpdater)
		{
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x00007639 File Offset: 0x00005839
		public void SecondUpdate()
		{
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x0000763B File Offset: 0x0000583B
		public void Start(int duration)
		{
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x0000763D File Offset: 0x0000583D
		public void Pause()
		{
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x0000763F File Offset: 0x0000583F
		public void Resume()
		{
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x00007641 File Offset: 0x00005841
		public void Stop()
		{
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x00007643 File Offset: 0x00005843
		public int GetRemainingTime()
		{
			return 0;
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x00007646 File Offset: 0x00005846
		private void OnTimeTick()
		{
		}

		// Token: 0x04000B5B RID: 2907
		private CustomUpdater _customUpdater;

		// Token: 0x04000B5C RID: 2908
		private int _remainingTime;

		// Token: 0x04000B5D RID: 2909
		private bool _isPaused;
	}
}
