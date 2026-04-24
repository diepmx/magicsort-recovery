using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x02000492 RID: 1170
	public interface ITransform
	{
		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06002070 RID: 8304
		// (set) Token: 0x06002071 RID: 8305
		Vector3 Position { get; set; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06002072 RID: 8306
		// (set) Token: 0x06002073 RID: 8307
		Quaternion Rotation { get; set; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06002074 RID: 8308
		// (set) Token: 0x06002075 RID: 8309
		Vector3 LocalPosition { get; set; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06002076 RID: 8310
		// (set) Token: 0x06002077 RID: 8311
		Vector3 LocalScale { get; set; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06002078 RID: 8312
		// (set) Token: 0x06002079 RID: 8313
		Quaternion LocalRotation { get; set; }

		// Token: 0x0600207A RID: 8314
		void SetParent(ITransform parent);

		// Token: 0x0600207B RID: 8315
		Transform GetTransform();

		// Token: 0x0600207C RID: 8316
		ITransform GetParent();
	}
}
