using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000D RID: 13
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000077 RID: 119 RVA: 0x000026E6 File Offset: 0x000008E6
		public AddressAttribute()
		{
		}

		// Token: 0x04000020 RID: 32
		public string RVA;

		// Token: 0x04000021 RID: 33
		public string Offset;

		// Token: 0x04000022 RID: 34
		public string VA;

		// Token: 0x04000023 RID: 35
		public string Slot;
	}
}
