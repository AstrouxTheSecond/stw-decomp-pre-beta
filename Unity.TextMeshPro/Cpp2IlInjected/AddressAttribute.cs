using System;

namespace Cpp2IlInjected
{
	// Token: 0x020000AE RID: 174
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000654 RID: 1620 RVA: 0x0000488E File Offset: 0x00002A8E
		public AddressAttribute()
		{
		}

		// Token: 0x04000620 RID: 1568
		public string RVA;

		// Token: 0x04000621 RID: 1569
		public string Offset;

		// Token: 0x04000622 RID: 1570
		public string VA;

		// Token: 0x04000623 RID: 1571
		public string Slot;
	}
}
