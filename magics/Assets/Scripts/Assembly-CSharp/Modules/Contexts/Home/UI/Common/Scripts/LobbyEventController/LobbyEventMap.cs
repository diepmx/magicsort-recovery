using System;
using System.Collections.Generic;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController
{
	// Token: 0x0200070C RID: 1804
	public class LobbyEventMap
	{
		// Token: 0x060038D9 RID: 14553 RVA: 0x00012D61 File Offset: 0x00010F61
		public void Initialize()
		{
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x00012D63 File Offset: 0x00010F63
		private void InitializesEventServices()
		{
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x00029AFC File Offset: 0x00027CFC
		public LobbyIconPositionType GetPositionType(ILobbyShownService service)
		{
			return LobbyIconPositionType.Left;
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x00012D65 File Offset: 0x00010F65
		public HashSet<ILobbyShownService> GetLobbyMap(LobbyIconPositionType position)
		{
			return null;
		}

		// Token: 0x04002050 RID: 8272
		private HashSet<ILobbyShownService> _rightServices;

		// Token: 0x04002051 RID: 8273
		private HashSet<ILobbyShownService> _leftServices;

		// Token: 0x04002052 RID: 8274
		private Container _container;
	}
}
