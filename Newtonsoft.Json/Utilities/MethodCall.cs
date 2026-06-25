using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000068 RID: 104
	// (Invoke) Token: 0x06000203 RID: 515
	[Token(Token = "0x2000068")]
	internal delegate TResult MethodCall<T, TResult>(T target, [Attribute(Name = "NullableAttribute", RVA = "0x25C50", Offset = "0x25050")] params object[] args);
}
