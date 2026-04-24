using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B12 RID: 2834
	public class BroomStreakPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06006194 RID: 24980 RVA: 0x0001FDCC File Offset: 0x0001DFCC
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06006195 RID: 24981 RVA: 0x0001FDCE File Offset: 0x0001DFCE
		private void SetFallDownView()
		{
		}

		// Token: 0x06006196 RID: 24982 RVA: 0x0001FDD0 File Offset: 0x0001DFD0
		private void MarkEventIntroduced()
		{
		}

		// Token: 0x06006197 RID: 24983 RVA: 0x0001FDD2 File Offset: 0x0001DFD2
		private void SetFirstShowEverView()
		{
		}

		// Token: 0x06006198 RID: 24984 RVA: 0x0001FDD4 File Offset: 0x0001DFD4
		private void PlayFirstShowEverAnimations()
		{
		}

		// Token: 0x06006199 RID: 24985 RVA: 0x0001FDD6 File Offset: 0x0001DFD6
		private Task OpenAutomaticallyInfoPopUp()
		{
			return null;
		}

		// Token: 0x0600619A RID: 24986 RVA: 0x0001FDD9 File Offset: 0x0001DFD9
		private void SetFirstShowView()
		{
		}

		// Token: 0x0600619B RID: 24987 RVA: 0x0001FDDB File Offset: 0x0001DFDB
		private void SetInProgressView()
		{
		}

		// Token: 0x0600619C RID: 24988 RVA: 0x0001FDDD File Offset: 0x0001DFDD
		private void SetResultView()
		{
		}

		// Token: 0x0600619D RID: 24989 RVA: 0x0001FDDF File Offset: 0x0001DFDF
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600619E RID: 24990 RVA: 0x0001FDE2 File Offset: 0x0001DFE2
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600619F RID: 24991 RVA: 0x0001FDE5 File Offset: 0x0001DFE5
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400385A RID: 14426
		[SerializeField]
		private BroomStreakView _broomStreakView;

		// Token: 0x0400385B RID: 14427
		[SerializeField]
		private GameObject _continueButton;

		// Token: 0x0400385C RID: 14428
		[SerializeField]
		private GameObject _closeButton;

		// Token: 0x0400385D RID: 14429
		[SerializeField]
		private TextMeshPro[] _headerBroomTexts;

		// Token: 0x0400385E RID: 14430
		[SerializeField]
		private TextMeshPro[] _headerStreakTexts;

		// Token: 0x0400385F RID: 14431
		private BroomStreakService _broomStreakService;

		// Token: 0x04003860 RID: 14432
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
