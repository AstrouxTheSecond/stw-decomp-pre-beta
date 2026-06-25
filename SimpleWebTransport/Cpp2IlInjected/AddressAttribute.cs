using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200002D RID: 45
	internal class AddressAttribute : Attribute
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x0000242E File Offset: 0x0000062E
		public AddressAttribute()
		{
		}

		// Token: 0x0400009D RID: 157
		public string RVA;

		// Token: 0x0400009E RID: 158
		public string Offset;

		// Token: 0x0400009F RID: 159
		public string VA;

		// Token: 0x040000A0 RID: 160
		public string Slot;
	}
}
