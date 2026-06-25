using System;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x0200027E RID: 638
	[Token(Token = "0x200027E")]
	internal class StringResultHandler : SearchResultHandler<string>
	{
		// Token: 0x0600165E RID: 5726 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600165E")]
		[Address(RVA = "0x7F92A0", Offset = "0x7F86A0", VA = "0x107F92A0")]
		internal StringResultHandler(bool includeFiles, bool includeDirs)
		{
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x0000F8A0 File Offset: 0x0000DAA0
		[Token(Token = "0x600165F")]
		[Address(RVA = "0x7F91E0", Offset = "0x7F85E0", VA = "0x107F91E0", Slot = "4")]
		internal override bool IsResultIncluded(SearchResult result)
		{
			return default(bool);
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001660")]
		[Address(RVA = "0x1C9500", Offset = "0x1C8900", VA = "0x101C9500", Slot = "5")]
		internal override string CreateObject(SearchResult result)
		{
			return null;
		}

		// Token: 0x04000BB4 RID: 2996
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BB4")]
		private bool _includeFiles;

		// Token: 0x04000BB5 RID: 2997
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000BB5")]
		private bool _includeDirs;
	}
}
