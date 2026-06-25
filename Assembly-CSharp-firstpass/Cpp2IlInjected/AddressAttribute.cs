using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000021 RID: 33
	internal class AddressAttribute : Attribute
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x000025C2 File Offset: 0x000007C2
		public AddressAttribute()
		{
		}

		// Token: 0x04000070 RID: 112
		public string RVA;

		// Token: 0x04000071 RID: 113
		public string Offset;

		// Token: 0x04000072 RID: 114
		public string VA;

		// Token: 0x04000073 RID: 115
		public string Slot;
	}
}
