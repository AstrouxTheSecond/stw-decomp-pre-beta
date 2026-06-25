using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000017 RID: 23
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000075 RID: 117 RVA: 0x0000233A File Offset: 0x0000053A
		public AddressAttribute()
		{
		}

		// Token: 0x040000A4 RID: 164
		public string RVA;

		// Token: 0x040000A5 RID: 165
		public string Offset;

		// Token: 0x040000A6 RID: 166
		public string VA;

		// Token: 0x040000A7 RID: 167
		public string Slot;
	}
}
