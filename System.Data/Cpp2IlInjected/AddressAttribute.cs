using System;

namespace Cpp2IlInjected
{
	// Token: 0x020000E4 RID: 228
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000C96 RID: 3222 RVA: 0x000073DA File Offset: 0x000055DA
		public AddressAttribute()
		{
		}

		// Token: 0x04000483 RID: 1155
		public string RVA;

		// Token: 0x04000484 RID: 1156
		public string Offset;

		// Token: 0x04000485 RID: 1157
		public string VA;

		// Token: 0x04000486 RID: 1158
		public string Slot;
	}
}
