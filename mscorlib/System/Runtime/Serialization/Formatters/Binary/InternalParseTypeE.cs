using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000433 RID: 1075
	[Token(Token = "0x2000433")]
	[Serializable]
	internal enum InternalParseTypeE
	{
		// Token: 0x040013B7 RID: 5047
		[Token(Token = "0x40013B7")]
		Empty,
		// Token: 0x040013B8 RID: 5048
		[Token(Token = "0x40013B8")]
		SerializedStreamHeader,
		// Token: 0x040013B9 RID: 5049
		[Token(Token = "0x40013B9")]
		Object,
		// Token: 0x040013BA RID: 5050
		[Token(Token = "0x40013BA")]
		Member,
		// Token: 0x040013BB RID: 5051
		[Token(Token = "0x40013BB")]
		ObjectEnd,
		// Token: 0x040013BC RID: 5052
		[Token(Token = "0x40013BC")]
		MemberEnd,
		// Token: 0x040013BD RID: 5053
		[Token(Token = "0x40013BD")]
		Headers,
		// Token: 0x040013BE RID: 5054
		[Token(Token = "0x40013BE")]
		HeadersEnd,
		// Token: 0x040013BF RID: 5055
		[Token(Token = "0x40013BF")]
		SerializedStreamHeaderEnd,
		// Token: 0x040013C0 RID: 5056
		[Token(Token = "0x40013C0")]
		Envelope,
		// Token: 0x040013C1 RID: 5057
		[Token(Token = "0x40013C1")]
		EnvelopeEnd,
		// Token: 0x040013C2 RID: 5058
		[Token(Token = "0x40013C2")]
		Body,
		// Token: 0x040013C3 RID: 5059
		[Token(Token = "0x40013C3")]
		BodyEnd
	}
}
