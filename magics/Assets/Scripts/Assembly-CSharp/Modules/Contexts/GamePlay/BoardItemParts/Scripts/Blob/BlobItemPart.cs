using System;
using DG.Tweening;
using Modules.Infrastructure.Common.Scripts.Component;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItemParts.Scripts.Blob
{
	// Token: 0x02000428 RID: 1064
	public class BlobItemPart : AItemPart
	{
		// Token: 0x060019FC RID: 6652 RVA: 0x00008EC1 File Offset: 0x000070C1
		protected override void OnInitialize()
		{
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x00008EC3 File Offset: 0x000070C3
		protected override void OnSpawn()
		{
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00008EC5 File Offset: 0x000070C5
		protected override void OnRecycle()
		{
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x00008EC7 File Offset: 0x000070C7
		public void Prepare(int sortOrder)
		{
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x00008EC9 File Offset: 0x000070C9
		public float GetFirstPathDuration(Vector3 getBlobUpPosition)
		{
			return 0f;
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x00008ED0 File Offset: 0x000070D0
		public void PlayBlobDownAnimation(Vector3 getBlobUpPosition, Vector3 waterLineDropEndPosition, int bottleCountInBetween)
		{
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x00008ED2 File Offset: 0x000070D2
		public float GetTotalBlobPathDuration(Vector3 getBlobUpPosition, Vector3 waterLineDropEndPosition)
		{
			return 0f;
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x00008ED9 File Offset: 0x000070D9
		public void PlayBlobUpAnimation(Vector3 originBottleBlobPosition, int height, int heightInWater)
		{
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x00008EDB File Offset: 0x000070DB
		public void SetColor(Color blobColor)
		{
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x00008EDD File Offset: 0x000070DD
		public void PlayResetScale()
		{
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x00008EDF File Offset: 0x000070DF
		public Sequence PlayBlobDeselect(float blobTargetYPosition)
		{
			return null;
		}

		// Token: 0x04000E1F RID: 3615
		private BlobView _blobView;
	}
}
