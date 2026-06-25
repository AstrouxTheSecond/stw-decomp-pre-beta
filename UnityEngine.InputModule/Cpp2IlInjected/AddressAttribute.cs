using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000006 RID: 6
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002052 File Offset: 0x00000252
		public AddressAttribute()
		{
		}

		// Token: 0x0400000F RID: 15
		public string RVA;

		// Token: 0x04000010 RID: 16
		public string Offset;

		// Token: 0x04000011 RID: 17
		public string VA;

		// Token: 0x04000012 RID: 18
		public string Slot;
	}
}
