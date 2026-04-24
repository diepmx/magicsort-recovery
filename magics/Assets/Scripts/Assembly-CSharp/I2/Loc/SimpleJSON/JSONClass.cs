using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace I2.Loc.SimpleJSON
{
	// Token: 0x02000C7E RID: 3198
	public class JSONClass : JSONNode, IEnumerable
	{
		// Token: 0x170014B5 RID: 5301
		public override JSONNode this[string aKey]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170014B6 RID: 5302
		public override JSONNode this[int aIndex]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x0600706A RID: 28778 RVA: 0x00023D0C File Offset: 0x00021F0C
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600706B RID: 28779 RVA: 0x00023D0F File Offset: 0x00021F0F
		public override void Add(string aKey, JSONNode aItem)
		{
		}

		// Token: 0x0600706C RID: 28780 RVA: 0x00023D11 File Offset: 0x00021F11
		public override JSONNode Remove(string aKey)
		{
			return null;
		}

		// Token: 0x0600706D RID: 28781 RVA: 0x00023D14 File Offset: 0x00021F14
		public override JSONNode Remove(int aIndex)
		{
			return null;
		}

		// Token: 0x0600706E RID: 28782 RVA: 0x00023D17 File Offset: 0x00021F17
		public override JSONNode Remove(JSONNode aNode)
		{
			return null;
		}

		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x0600706F RID: 28783 RVA: 0x00023D1A File Offset: 0x00021F1A
		public override IEnumerable<JSONNode> Childs
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007070 RID: 28784 RVA: 0x00023D1D File Offset: 0x00021F1D
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06007071 RID: 28785 RVA: 0x00023D20 File Offset: 0x00021F20
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06007072 RID: 28786 RVA: 0x00023D23 File Offset: 0x00021F23
		public override string ToString(string aPrefix)
		{
			return null;
		}

		// Token: 0x06007073 RID: 28787 RVA: 0x00023D26 File Offset: 0x00021F26
		public override void Serialize(BinaryWriter aWriter)
		{
		}

		// Token: 0x04004013 RID: 16403
		private Dictionary<string, JSONNode> m_Dict;
	}
}
