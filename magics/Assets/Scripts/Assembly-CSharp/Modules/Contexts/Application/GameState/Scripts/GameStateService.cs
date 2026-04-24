using System;

namespace Modules.Contexts.Application.GameState.Scripts
{
	// Token: 0x02000BD9 RID: 3033
	public class GameStateService
	{
		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x060068B4 RID: 26804 RVA: 0x00021E7A File Offset: 0x0002007A
		// (set) Token: 0x060068B5 RID: 26805 RVA: 0x00021E82 File Offset: 0x00020082
		public GameStateType CurrentGameState { get; private set; }

		// Token: 0x060068B7 RID: 26807 RVA: 0x00021E93 File Offset: 0x00020093
		public void Initialize()
		{
		}

		// Token: 0x060068B8 RID: 26808 RVA: 0x00021E95 File Offset: 0x00020095
		public void ChangeGameState(GameStateType gameStateType)
		{
		}

		// Token: 0x060068B9 RID: 26809 RVA: 0x00021E97 File Offset: 0x00020097
		public void Dispose()
		{
		}
	}
}
