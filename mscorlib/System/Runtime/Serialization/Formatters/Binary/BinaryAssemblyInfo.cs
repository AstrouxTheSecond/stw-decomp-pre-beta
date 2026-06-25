using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200041A RID: 1050
	[Token(Token = "0x200041A")]
	internal sealed class BinaryAssemblyInfo
	{
		// Token: 0x060021CE RID: 8654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021CE")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal BinaryAssemblyInfo(string assemblyString)
		{
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021CF")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal BinaryAssemblyInfo(string assemblyString, Assembly assembly)
		{
		}

		// Token: 0x060021D0 RID: 8656 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60021D0")]
		[Address(RVA = "0x65E0C0", Offset = "0x65D4C0", VA = "0x1065E0C0")]
		internal Assembly GetAssembly()
		{
			return null;
		}

		// Token: 0x040012FC RID: 4860
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012FC")]
		internal string assemblyString;

		// Token: 0x040012FD RID: 4861
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012FD")]
		private Assembly assembly;
	}
}
