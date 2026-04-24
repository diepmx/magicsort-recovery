using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace I2.Loc.SimpleJSON
{
	// Token: 0x02000C7D RID: 3197
	public class JSONArray : JSONNode, IEnumerable
	{
		// Token: 0x170014B1 RID: 5297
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

		// Token: 0x170014B2 RID: 5298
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

		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x0600705C RID: 28764 RVA: 0x00023CE1 File Offset: 0x00021EE1
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600705D RID: 28765 RVA: 0x00023CE4 File Offset: 0x00021EE4
		public override void Add(string aKey, JSONNode aItem)
		{
		}

		// Token: 0x0600705E RID: 28766 RVA: 0x00023CE6 File Offset: 0x00021EE6
		public override JSONNode Remove(int aIndex)
		{
			return null;
		}

		// Token: 0x0600705F RID: 28767 RVA: 0x00023CE9 File Offset: 0x00021EE9
		public override JSONNode Remove(JSONNode aNode)
		{
			return null;
		}

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x06007060 RID: 28768 RVA: 0x00023CEC File Offset: 0x00021EEC
		public override IEnumerable<JSONNode> Childs
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007061 RID: 28769 RVA: 0x00023CEF File Offset: 0x00021EEF
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06007062 RID: 28770 RVA: 0x00023CF2 File Offset: 0x00021EF2
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06007063 RID: 28771 RVA: 0x00023CF5 File Offset: 0x00021EF5
		public override string ToString(string aPrefix)
		{
			return null;
		}

		// Token: 0x06007064 RID: 28772 RVA: 0x00023CF8 File Offset: 0x00021EF8
		public override void Serialize(BinaryWriter aWriter)
		{
		}

		// Token: 0x04004012 RID: 16402
		private List<JSONNode> m_List;
	}
}
