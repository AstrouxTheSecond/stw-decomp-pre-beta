using System;
using Cpp2IlInjected;

namespace UnityEngineInternal.Input
{
	// Token: 0x02000002 RID: 2
	// (Invoke) Token: 0x06000002 RID: 2
	[Token(Token = "0x2000002")]
	internal unsafe delegate void NativeUpdateCallback(NativeInputUpdateType updateType, NativeInputEventBuffer* buffer);
}
