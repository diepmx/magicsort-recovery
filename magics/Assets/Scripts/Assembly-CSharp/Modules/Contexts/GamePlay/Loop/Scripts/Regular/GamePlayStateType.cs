using System;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000367 RID: 871
	public enum GamePlayStateType
	{
		// Token: 0x04000A35 RID: 2613
		None,
		// Token: 0x04000A36 RID: 2614
		FromHomeToGamePlayState,
		// Token: 0x04000A37 RID: 2615
		PlayingState,
		// Token: 0x04000A38 RID: 2616
		StuckState,
		// Token: 0x04000A39 RID: 2617
		PlayOnState,
		// Token: 0x04000A3A RID: 2618
		LoseState,
		// Token: 0x04000A3B RID: 2619
		WaitingForStartAfterLoseState,
		// Token: 0x04000A3C RID: 2620
		WinState,
		// Token: 0x04000A3D RID: 2621
		GamePlaySceneToHomeSceneState = 9,
		// Token: 0x04000A3E RID: 2622
		QuitPressedState,
		// Token: 0x04000A3F RID: 2623
		ResumePlayingAfterQuit,
		// Token: 0x04000A40 RID: 2624
		QuitState,
		// Token: 0x04000A41 RID: 2625
		WaitingForStartAfterQuitState
	}
}
