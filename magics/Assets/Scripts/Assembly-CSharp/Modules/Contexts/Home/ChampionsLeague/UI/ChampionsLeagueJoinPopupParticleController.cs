using System;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AB4 RID: 2740
	public class ChampionsLeagueJoinPopupParticleController : MonoBehaviour
	{
		// Token: 0x06005CF0 RID: 23792 RVA: 0x0001E492 File Offset: 0x0001C692
		public void PlayDoorParticle()
		{
		}

		// Token: 0x06005CF1 RID: 23793 RVA: 0x0001E494 File Offset: 0x0001C694
		public void PlayEntranceParticle()
		{
		}

		// Token: 0x04003612 RID: 13842
		[SerializeField]
		private ParticleSystem _doorParticle;

		// Token: 0x04003613 RID: 13843
		[SerializeField]
		private ParticleSystem _entranceParticle;
	}
}
