using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x02000944 RID: 2372
	public class MagicBottleCongratsPopUpArguments : PopUpArguments
	{
		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06004F5E RID: 20318 RVA: 0x00019EB2 File Offset: 0x000180B2
		// (set) Token: 0x06004F5F RID: 20319 RVA: 0x00019EBA File Offset: 0x000180BA
		public Vector3 MagicBottleSpawnPosition { get; private set; }

		// Token: 0x06004F60 RID: 20320 RVA: 0x00019EC3 File Offset: 0x000180C3
		public MagicBottleCongratsPopUpArguments(Vector3 magicBottleSpawnPosition)
		{
		}
	}
}
