using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000003 RID: 3
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002053 File Offset: 0x00000253
		public AddressAttribute()
		{
		}

		// Token: 0x04000001 RID: 1
		public string RVA;

		// Token: 0x04000002 RID: 2
		public string Offset;

		// Token: 0x04000003 RID: 3
		public string VA;

		// Token: 0x04000004 RID: 4
		public string Slot;
	}
}
