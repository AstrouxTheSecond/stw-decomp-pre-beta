using System;
using Cpp2IlInjected;
using UnityEngine;

// Token: 0x02000002 RID: 2
[Token(Token = "0x2000002")]
[AttributeUsage(AttributeTargets.Field)]
public class HelpAttribute : PropertyAttribute
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000001")]
	[Address(RVA = "0xA121E0", Offset = "0xA115E0", VA = "0x10A121E0")]
	public HelpAttribute(string text, MessageType type = MessageType.Info)
	{
	}

	// Token: 0x04000001 RID: 1
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000001")]
	public readonly string text;

	// Token: 0x04000002 RID: 2
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000002")]
	public readonly MessageType type;
}
