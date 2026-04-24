using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x02000488 RID: 1160
	public class BasicTransform : ITransform
	{
		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001FE5 RID: 8165 RVA: 0x00028F14 File Offset: 0x00027114
		// (set) Token: 0x06001FE6 RID: 8166 RVA: 0x0000AE6C File Offset: 0x0000906C
		public Vector3 Position
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001FE7 RID: 8167 RVA: 0x00028F2C File Offset: 0x0002712C
		// (set) Token: 0x06001FE8 RID: 8168 RVA: 0x0000AE6E File Offset: 0x0000906E
		public Quaternion Rotation
		{
			get
			{
				return default(Quaternion);
			}
			set
			{
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001FE9 RID: 8169 RVA: 0x00028F44 File Offset: 0x00027144
		// (set) Token: 0x06001FEA RID: 8170 RVA: 0x0000AE70 File Offset: 0x00009070
		public Vector3 LocalPosition
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001FEB RID: 8171 RVA: 0x00028F5C File Offset: 0x0002715C
		// (set) Token: 0x06001FEC RID: 8172 RVA: 0x0000AE72 File Offset: 0x00009072
		public Vector3 LocalScale
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001FED RID: 8173 RVA: 0x00028F74 File Offset: 0x00027174
		// (set) Token: 0x06001FEE RID: 8174 RVA: 0x0000AE74 File Offset: 0x00009074
		public Quaternion LocalRotation
		{
			get
			{
				return default(Quaternion);
			}
			set
			{
			}
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x0000AE76 File Offset: 0x00009076
		public BasicTransform(Transform transform)
		{
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x0000AE7E File Offset: 0x0000907E
		public Transform GetTransform()
		{
			return null;
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x0000AE81 File Offset: 0x00009081
		public void SetParent(ITransform parent)
		{
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x0000AE83 File Offset: 0x00009083
		public ITransform GetParent()
		{
			return null;
		}

		// Token: 0x0400113F RID: 4415
		private readonly Transform _transform;

		// Token: 0x04001140 RID: 4416
		private ITransform _parent;
	}
}
