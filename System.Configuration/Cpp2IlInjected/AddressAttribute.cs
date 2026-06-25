using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000B RID: 11
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000012 RID: 18 RVA: 0x0000209E File Offset: 0x0000029E
		public AddressAttribute()
		{
		}

		// Token: 0x04000005 RID: 5
		public string RVA;

		// Token: 0x04000006 RID: 6
		public string Offset;

		// Token: 0x04000007 RID: 7
		public string VA;

		// Token: 0x04000008 RID: 8
		public string Slot;
	}
}
