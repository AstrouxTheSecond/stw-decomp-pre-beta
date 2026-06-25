using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections.ObjectModel
{
	/// <summary>Represents a read-only, generic collection of key/value pairs.</summary>
	/// <typeparam name="TKey">The type of keys in the dictionary.</typeparam>
	/// <typeparam name="TValue">The type of values in the dictionary.</typeparam>
	// Token: 0x0200057C RID: 1404
	[Token(Token = "0x200057C")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x31520", Offset = "0x30920")]
	[DebuggerTypeProxy(typeof(Mscorlib_DictionaryDebugView<, >))]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x31520", Offset = "0x30920")]
	[Serializable]
	public class ReadOnlyDictionary<TKey, TValue>
	{
	}
}
