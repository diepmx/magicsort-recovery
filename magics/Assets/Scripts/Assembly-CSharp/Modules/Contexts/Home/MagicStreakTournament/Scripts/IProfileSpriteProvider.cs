using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.DI;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x02000877 RID: 2167
	public interface IProfileSpriteProvider : IDisposable
	{
		// Token: 0x060045DB RID: 17883
		void Initialize(ProfileSpriteCacheService profileSpriteCacheService, CustomUpdater customUpdater, IPlayerService playerService);

		// Token: 0x060045DC RID: 17884
		bool IsInitialized();

		// Token: 0x060045DD RID: 17885
		void TryLoadRequestedSprites(List<ProfileSpriteCacheRequest> profileSpriteCacheRequests);
	}
}
