using System;
using Modules.Infrastructure.AssetManagement;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x0200096B RID: 2411
	public class JourneyHomePosterHandler : MonoBehaviour
	{
		// Token: 0x06005040 RID: 20544 RVA: 0x0001A25A File Offset: 0x0001845A
		private void Awake()
		{
		}

		// Token: 0x06005041 RID: 20545 RVA: 0x0001A25C File Offset: 0x0001845C
		private void OnDestroy()
		{
		}

		// Token: 0x06005042 RID: 20546 RVA: 0x0001A25E File Offset: 0x0001845E
		public void SetPoster(string id)
		{
		}

		// Token: 0x06005043 RID: 20547 RVA: 0x0001A260 File Offset: 0x00018460
		private void SetPosterSprite(string id, GameObject poster)
		{
		}

		// Token: 0x04002E20 RID: 11808
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04002E21 RID: 11809
		private int currentIndex;

		// Token: 0x04002E22 RID: 11810
		private AssetManager _assetManager;

		// Token: 0x04002E23 RID: 11811
		private JourneyService _journeyService;

		// Token: 0x04002E24 RID: 11812
		private string _posterId;

		// Token: 0x04002E25 RID: 11813
		private GameObject _instantiatedPoster;
	}
}
