using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000007 RID: 7
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600000F RID: 15 RVA: 0x000020DE File Offset: 0x000002DE
		public AddressAttribute()
		{
		}

		// Token: 0x04000007 RID: 7
		public string RVA;

		// Token: 0x04000008 RID: 8
		public string Offset;

		// Token: 0x04000009 RID: 9
		public string VA;

		// Token: 0x0400000A RID: 10
		public string Slot;
	}
}
