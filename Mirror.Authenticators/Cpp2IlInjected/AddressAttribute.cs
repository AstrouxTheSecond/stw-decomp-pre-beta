using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000C RID: 12
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00002296 File Offset: 0x00000496
		public AddressAttribute()
		{
		}

		// Token: 0x04000016 RID: 22
		public string RVA;

		// Token: 0x04000017 RID: 23
		public string Offset;

		// Token: 0x04000018 RID: 24
		public string VA;

		// Token: 0x04000019 RID: 25
		public string Slot;
	}
}
