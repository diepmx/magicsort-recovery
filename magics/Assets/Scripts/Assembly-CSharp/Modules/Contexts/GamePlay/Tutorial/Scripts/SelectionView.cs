using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Pool;
using UnityEngine;
using UnityEngine.Serialization;

namespace Modules.Contexts.GamePlay.Tutorial.Scripts
{
	// Token: 0x0200032B RID: 811
	public class SelectionView : MonoBehaviour
	{
		// Token: 0x06000F4B RID: 3915 RVA: 0x000058E4 File Offset: 0x00003AE4
		private void Awake()
		{
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x000058E6 File Offset: 0x00003AE6
		public void ShowSelectionAt(Vector3 rootTransformPosition, bool isSuccess)
		{
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x000058E8 File Offset: 0x00003AE8
		private void ShowSelectionSuccessAt(Vector3 position)
		{
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x000058EA File Offset: 0x00003AEA
		private void ShowSelectionFailAt(Vector3 position)
		{
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x000058EC File Offset: 0x00003AEC
		public void HideAll()
		{
		}

		// Token: 0x0400085A RID: 2138
		private Pool<SelectionSuccessFailView> _selectionSuccessPool;

		// Token: 0x0400085B RID: 2139
		private Pool<SelectionSuccessFailView> _selectionFailPool;

		// Token: 0x0400085C RID: 2140
		[FormerlySerializedAs("_selectionSuccessGo")]
		[SerializeField]
		private GameObject _selectionSuccessPrefab;

		// Token: 0x0400085D RID: 2141
		[FormerlySerializedAs("_selectionFailGo")]
		[SerializeField]
		private GameObject _selectionFailPrefab;

		// Token: 0x0400085E RID: 2142
		private List<SelectionSuccessFailView> _selectionSuccessUsingPool;

		// Token: 0x0400085F RID: 2143
		private List<SelectionSuccessFailView> _selectionFailPoolUsingPool;
	}
}
