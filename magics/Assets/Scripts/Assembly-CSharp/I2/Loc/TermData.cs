using System;
using System.Collections.Generic;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C63 RID: 3171
	[Serializable]
	public class TermData
	{
		// Token: 0x06006FC1 RID: 28609 RVA: 0x00023AA9 File Offset: 0x00021CA9
		public string GetTranslation(int idx, string specialization = null, bool editMode = false)
		{
			return null;
		}

		// Token: 0x06006FC2 RID: 28610 RVA: 0x00023AAC File Offset: 0x00021CAC
		public void SetTranslation(int idx, string translation, string specialization = null)
		{
		}

		// Token: 0x06006FC3 RID: 28611 RVA: 0x00023AAE File Offset: 0x00021CAE
		public void RemoveSpecialization(string specialization)
		{
		}

		// Token: 0x06006FC4 RID: 28612 RVA: 0x00023AB0 File Offset: 0x00021CB0
		public void RemoveSpecialization(int idx, string specialization)
		{
		}

		// Token: 0x06006FC5 RID: 28613 RVA: 0x00023AB2 File Offset: 0x00021CB2
		public bool IsAutoTranslated(int idx, bool IsTouch)
		{
			return false;
		}

		// Token: 0x06006FC6 RID: 28614 RVA: 0x00023AB5 File Offset: 0x00021CB5
		public void Validate()
		{
		}

		// Token: 0x06006FC7 RID: 28615 RVA: 0x00023AB7 File Offset: 0x00021CB7
		public bool IsTerm(string name, bool allowCategoryMistmatch)
		{
			return false;
		}

		// Token: 0x06006FC8 RID: 28616 RVA: 0x00023ABA File Offset: 0x00021CBA
		public bool HasSpecializations()
		{
			return false;
		}

		// Token: 0x06006FC9 RID: 28617 RVA: 0x00023ABD File Offset: 0x00021CBD
		public List<string> GetAllSpecializations()
		{
			return null;
		}

		// Token: 0x04003F95 RID: 16277
		public string Term;

		// Token: 0x04003F96 RID: 16278
		public eTermType TermType;

		// Token: 0x04003F97 RID: 16279
		[NonSerialized]
		public string Description;

		// Token: 0x04003F98 RID: 16280
		public string[] Languages;

		// Token: 0x04003F99 RID: 16281
		public byte[] Flags;

		// Token: 0x04003F9A RID: 16282
		[SerializeField]
		private string[] Languages_Touch;
	}
}
