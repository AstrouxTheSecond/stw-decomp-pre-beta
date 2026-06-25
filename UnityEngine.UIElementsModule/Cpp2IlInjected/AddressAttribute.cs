using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200009C RID: 156
	internal class AddressAttribute : Attribute
	{
		// Token: 0x060002EB RID: 747 RVA: 0x00003406 File Offset: 0x00001606
		public AddressAttribute()
		{
		}

		// Token: 0x040001D2 RID: 466
		public string RVA;

		// Token: 0x040001D3 RID: 467
		public string Offset;

		// Token: 0x040001D4 RID: 468
		public string VA;

		// Token: 0x040001D5 RID: 469
		public string Slot;
	}
}
