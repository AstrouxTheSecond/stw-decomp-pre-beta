using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000013 RID: 19
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000032 RID: 50 RVA: 0x0000215A File Offset: 0x0000035A
		public AddressAttribute()
		{
		}

		// Token: 0x04000024 RID: 36
		public string RVA;

		// Token: 0x04000025 RID: 37
		public string Offset;

		// Token: 0x04000026 RID: 38
		public string VA;

		// Token: 0x04000027 RID: 39
		public string Slot;
	}
}
