using System;

namespace Cpp2IlInjected
{
	// Token: 0x020000C5 RID: 197
	internal class AddressAttribute : Attribute
	{
		// Token: 0x060006C2 RID: 1730 RVA: 0x00004966 File Offset: 0x00002B66
		public AddressAttribute()
		{
		}

		// Token: 0x0400031B RID: 795
		public string RVA;

		// Token: 0x0400031C RID: 796
		public string Offset;

		// Token: 0x0400031D RID: 797
		public string VA;

		// Token: 0x0400031E RID: 798
		public string Slot;
	}
}
