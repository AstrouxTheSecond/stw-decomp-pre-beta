using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000DA RID: 218
	[Token(Token = "0x20000DA")]
	[RequiredByNativeCode]
	public interface ISerializationCallbackReceiver
	{
		// Token: 0x060005CB RID: 1483
		[Token(Token = "0x60005CB")]
		[Address(Slot = "0")]
		[RequiredByNativeCode]
		void OnBeforeSerialize();

		// Token: 0x060005CC RID: 1484
		[Token(Token = "0x60005CC")]
		[Address(Slot = "1")]
		[RequiredByNativeCode]
		void OnAfterDeserialize();
	}
}
