using System;
using System.Collections.Generic;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController
{
	// Token: 0x0200070D RID: 1805
	public class LobbyEventsService : IService, IInitializable, IDisposable
	{
		// Token: 0x060038DE RID: 14558 RVA: 0x00012D70 File Offset: 0x00010F70
		public void Initialize()
		{
		}

		// Token: 0x060038DF RID: 14559 RVA: 0x00012D72 File Offset: 0x00010F72
		public bool CanShowService(ILobbyShownService service)
		{
			return false;
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x00012D75 File Offset: 0x00010F75
		private HashSet<ILobbyShownService> GetActiveServices(LobbyIconPositionType position, ILobbyShownService service = null)
		{
			return null;
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x00012D78 File Offset: 0x00010F78
		private string GetDebug(LobbyIconPositionType position, HashSet<ILobbyShownService> lobbyMap = null)
		{
			return null;
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x00012D7B File Offset: 0x00010F7B
		public void Dispose()
		{
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x00012D7D File Offset: 0x00010F7D
		public void Debug()
		{
		}

		// Token: 0x04002053 RID: 8275
		private LobbyEventMap _eventMap;

		// Token: 0x04002054 RID: 8276
		private Dictionary<LobbyIconPositionType, int> _availablePositions;
	}
}
