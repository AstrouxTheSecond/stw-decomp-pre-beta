using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Cpp2IlInjected;

namespace System.Resources
{
	// Token: 0x020001E7 RID: 487
	[Token(Token = "0x20001E7")]
	internal interface IResourceGroveler
	{
		// Token: 0x06001223 RID: 4643
		[Token(Token = "0x6001223")]
		[Address(Slot = "0")]
		ResourceSet GrovelForResourceSet(CultureInfo culture, Dictionary<string, ResourceSet> localResourceSets, bool tryParents, bool createIfNotExists, ref StackCrawlMark stackMark);
	}
}
