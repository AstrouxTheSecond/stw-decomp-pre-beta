using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001AE RID: 430
	[Token(Token = "0x20001AE")]
	internal class AutoWebProxyScriptEngine
	{
		// Token: 0x06000969 RID: 2409 RVA: 0x000054F0 File Offset: 0x000036F0
		[Token(Token = "0x6000969")]
		[Address(RVA = "0x8425D0", Offset = "0x8419D0", VA = "0x108425D0")]
		public bool GetProxies(Uri destination, out IList<string> proxyList)
		{
			return default(bool);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00005508 File Offset: 0x00003708
		[Token(Token = "0x600096A")]
		[Address(RVA = "0x8425D0", Offset = "0x8419D0", VA = "0x108425D0")]
		public bool GetProxies(Uri destination, out IList<string> proxyList, ref int syncStatus)
		{
			return default(bool);
		}
	}
}
