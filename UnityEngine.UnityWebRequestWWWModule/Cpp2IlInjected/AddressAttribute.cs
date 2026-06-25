using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000003 RID: 3
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600000A RID: 10 RVA: 0x0000209E File Offset: 0x0000029E
		public AddressAttribute()
		{
		}

		// Token: 0x04000002 RID: 2
		public string RVA;

		// Token: 0x04000003 RID: 3
		public string Offset;

		// Token: 0x04000004 RID: 4
		public string VA;

		// Token: 0x04000005 RID: 5
		public string Slot;
	}
}
