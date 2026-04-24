using System;
using Modules.Contexts.Home.Teams.Scripts.UI;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Inventory.Scripts.UI
{
	// Token: 0x02000BBC RID: 3004
	public class FreeLifeCounter : MonoBehaviour
	{
		// Token: 0x060067F5 RID: 26613 RVA: 0x00021A46 File Offset: 0x0001FC46
		private void Awake()
		{
		}

		// Token: 0x060067F6 RID: 26614 RVA: 0x00021A48 File Offset: 0x0001FC48
		private void OnDestroy()
		{
		}

		// Token: 0x060067F7 RID: 26615 RVA: 0x00021A4A File Offset: 0x0001FC4A
		private void FreeLivesUpdated()
		{
		}

		// Token: 0x060067F8 RID: 26616 RVA: 0x00021A4C File Offset: 0x0001FC4C
		private void UpdateCount(string arg1, string arg2)
		{
		}

		// Token: 0x060067F9 RID: 26617 RVA: 0x00021A4E File Offset: 0x0001FC4E
		private void SetFreeLifeCount()
		{
		}

		// Token: 0x04003C7C RID: 15484
		[SerializeField]
		private TMP_Text _countText;

		// Token: 0x04003C7D RID: 15485
		[SerializeField]
		private GameObject _countContainer;

		// Token: 0x04003C7E RID: 15486
		private TeamsService _teamsService;
	}
}
