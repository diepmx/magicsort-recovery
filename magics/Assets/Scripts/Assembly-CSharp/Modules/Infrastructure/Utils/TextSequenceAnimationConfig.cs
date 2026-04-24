using System;
using UnityEngine;

namespace Modules.Infrastructure.Utils
{
	// Token: 0x020000B8 RID: 184
	[CreateAssetMenu(fileName = "TextSequenceAnimationConfig", menuName = "Configs/TextSequenceAnimationConfig")]
	public class TextSequenceAnimationConfig : ScriptableObject
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x00003159 File Offset: 0x00001359
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x00003161 File Offset: 0x00001361
		public float ScaleDuration { get; private set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0000316A File Offset: 0x0000136A
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00003172 File Offset: 0x00001372
		public float DelayBetweenLetters { get; private set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0000317B File Offset: 0x0000137B
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x00003183 File Offset: 0x00001383
		public AnimationCurve DelayBetweenLettersCurve { get; private set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0000318C File Offset: 0x0000138C
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x00003194 File Offset: 0x00001394
		public Vector3 LetterStartScale { get; private set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0000319D File Offset: 0x0000139D
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x000031A5 File Offset: 0x000013A5
		public Vector3 TargetScale { get; private set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x000031AE File Offset: 0x000013AE
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x000031B6 File Offset: 0x000013B6
		public AnimationCurve ScaleCurve { get; private set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x000031BF File Offset: 0x000013BF
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x000031C7 File Offset: 0x000013C7
		public AnimationCurve MoveCurve { get; private set; }
	}
}
