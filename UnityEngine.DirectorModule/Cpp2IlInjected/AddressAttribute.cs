using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000003 RID: 3
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002052 File Offset: 0x00000252
		public AddressAttribute()
		{
		}

		// Token: 0x04000004 RID: 4
		public string RVA;

		// Token: 0x04000005 RID: 5
		public string Offset;

		// Token: 0x04000006 RID: 6
		public string VA;

		// Token: 0x04000007 RID: 7
		public string Slot;
	}
}
