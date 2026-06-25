using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000008 RID: 8
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00002082 File Offset: 0x00000282
		public AddressAttribute()
		{
		}

		// Token: 0x0400001F RID: 31
		public string RVA;

		// Token: 0x04000020 RID: 32
		public string Offset;

		// Token: 0x04000021 RID: 33
		public string VA;

		// Token: 0x04000022 RID: 34
		public string Slot;
	}
}
