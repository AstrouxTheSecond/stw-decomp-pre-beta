using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace UnityEngine.Scripting.APIUpdating
{
	// Token: 0x02000138 RID: 312
	[Token(Token = "0x2000138")]
	internal struct MovedFromAttributeData
	{
		// Token: 0x060007D2 RID: 2002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007D2")]
		[Address(RVA = "0xCA0990", Offset = "0xC9FD90", VA = "0x10CA0990")]
		public void Set(bool autoUpdateAPI, [Optional] string sourceNamespace, [Optional] string sourceAssembly, [Optional] string sourceClassName)
		{
		}

		// Token: 0x04000464 RID: 1124
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000464")]
		public string className;

		// Token: 0x04000465 RID: 1125
		[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000465")]
		public string nameSpace;

		// Token: 0x04000466 RID: 1126
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000466")]
		public string assembly;

		// Token: 0x04000467 RID: 1127
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000467")]
		public bool classHasChanged;

		// Token: 0x04000468 RID: 1128
		[Cpp2IlInjected.FieldOffset(Offset = "0xD")]
		[Token(Token = "0x4000468")]
		public bool nameSpaceHasChanged;

		// Token: 0x04000469 RID: 1129
		[Cpp2IlInjected.FieldOffset(Offset = "0xE")]
		[Token(Token = "0x4000469")]
		public bool assemblyHasChanged;

		// Token: 0x0400046A RID: 1130
		[Cpp2IlInjected.FieldOffset(Offset = "0xF")]
		[Token(Token = "0x400046A")]
		public bool autoUdpateAPI;
	}
}
