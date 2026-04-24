using System;
using Modules.Contexts.Home.ChampionsLeague.Services;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x02000962 RID: 2402
	public class ChampionsLeaguePosterView : MonoBehaviour
	{
		// Token: 0x0600500D RID: 20493 RVA: 0x0001A1BA File Offset: 0x000183BA
		private void Awake()
		{
		}

		// Token: 0x0600500E RID: 20494 RVA: 0x0001A1BC File Offset: 0x000183BC
		private void OnDestroy()
		{
		}

		// Token: 0x0600500F RID: 20495 RVA: 0x0001A1BE File Offset: 0x000183BE
		private void OnChampionsLeaguePosterSelected()
		{
		}

		// Token: 0x06005010 RID: 20496 RVA: 0x0001A1C0 File Offset: 0x000183C0
		private void PosterSelected(PosterViewModel obj)
		{
		}

		// Token: 0x06005011 RID: 20497 RVA: 0x0001A1C2 File Offset: 0x000183C2
		private void ChampionsLeaguePosterSelectionUpdated(bool selected)
		{
		}

		// Token: 0x06005012 RID: 20498 RVA: 0x0001A1C4 File Offset: 0x000183C4
		private void UpdateView()
		{
		}

		// Token: 0x04002DF8 RID: 11768
		[SerializeField]
		private GameObject _holder;

		// Token: 0x04002DF9 RID: 11769
		[SerializeField]
		private Button _selectButton;

		// Token: 0x04002DFA RID: 11770
		[SerializeField]
		private GameObject _inUseHolder;

		// Token: 0x04002DFB RID: 11771
		private ChampionsLeagueService _championsLeague;

		// Token: 0x04002DFC RID: 11772
		private bool _leaguePosterSelected;
	}
}
