using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000272 RID: 626
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000C16 RID: 3094 RVA: 0x000067DE File Offset: 0x000049DE
		public AddressAttribute()
		{
		}

		// Token: 0x0400045B RID: 1115
		public string RVA;

		// Token: 0x0400045C RID: 1116
		public string Offset;

		// Token: 0x0400045D RID: 1117
		public string VA;

		// Token: 0x0400045E RID: 1118
		public string Slot;
	}
}
