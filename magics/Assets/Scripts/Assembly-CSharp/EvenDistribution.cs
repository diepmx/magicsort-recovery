using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

// Token: 0x0200000D RID: 13
public class EvenDistribution : MonoBehaviour
{
	// Token: 0x0600002D RID: 45 RVA: 0x0000218E File Offset: 0x0000038E
	[Button]
	public void GetColliderYBounds()
	{
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00002190 File Offset: 0x00000390
	[Button]
	private void DistributeEvenlyOnY()
	{
	}

	// Token: 0x0400002E RID: 46
	public Collider2D ReferenceCollider;

	// Token: 0x0400002F RID: 47
	public List<Collider2D> colliders;

	// Token: 0x04000030 RID: 48
	public float minY;

	// Token: 0x04000031 RID: 49
	public float maxY;
}
