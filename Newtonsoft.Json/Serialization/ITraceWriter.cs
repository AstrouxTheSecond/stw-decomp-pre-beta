using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000090 RID: 144
	[Token(Token = "0x2000090")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface ITraceWriter
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002EB RID: 747
		[Token(Token = "0x17000079")]
		TraceLevel LevelFilter { [Token(Token = "0x60002EB")] [Address(Slot = "0")] get; }

		// Token: 0x060002EC RID: 748
		[Token(Token = "0x60002EC")]
		[Address(Slot = "1")]
		void Trace(TraceLevel level, string message, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] Exception ex);
	}
}
