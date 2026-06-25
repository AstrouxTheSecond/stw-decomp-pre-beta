using System;

namespace Cpp2IlInjected
{
	// Token: 0x020000E7 RID: 231
	internal class AddressAttribute : Attribute
	{
		// Token: 0x060004F8 RID: 1272 RVA: 0x0000380E File Offset: 0x00001A0E
		public AddressAttribute()
		{
		}

		// Token: 0x040002DB RID: 731
		public string RVA;

		// Token: 0x040002DC RID: 732
		public string Offset;

		// Token: 0x040002DD RID: 733
		public string VA;

		// Token: 0x040002DE RID: 734
		public string Slot;
	}
}
