using System;
using System.Reflection;
using System.Threading;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200015D RID: 349
	[Token(Token = "0x200015D")]
	internal sealed class TypeNameParser
	{
		// Token: 0x06000DF8 RID: 3576 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DF8")]
		[Address(RVA = "0xFF4A30", Offset = "0xFF3E30", VA = "0x10FF4A30")]
		internal static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError, bool ignoreCase, ref StackCrawlMark stackMark)
		{
			return null;
		}
	}
}
