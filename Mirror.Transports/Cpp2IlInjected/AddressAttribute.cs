using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000007 RID: 7
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00002356 File Offset: 0x00000556
		public AddressAttribute()
		{
		}

		// Token: 0x0400003C RID: 60
		public string RVA;

		// Token: 0x0400003D RID: 61
		public string Offset;

		// Token: 0x0400003E RID: 62
		public string VA;

		// Token: 0x0400003F RID: 63
		public string Slot;
	}
}
