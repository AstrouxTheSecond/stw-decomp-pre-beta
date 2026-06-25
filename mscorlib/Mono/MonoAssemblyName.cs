using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x2000014")]
	internal struct MonoAssemblyName
	{
		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000029")]
		internal IntPtr name;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400002A")]
		internal IntPtr culture;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400002B")]
		internal IntPtr hash_value;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400002C")]
		internal IntPtr public_key;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002D")]
		[FixedBuffer(typeof(byte), 17)]
		internal MonoAssemblyName.<public_key_token>e__FixedBuffer public_key_token;

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400002E")]
		internal uint hash_alg;

		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400002F")]
		internal uint hash_len;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000030")]
		internal uint flags;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000031")]
		internal ushort major;

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0x32")]
		[Token(Token = "0x4000032")]
		internal ushort minor;

		// Token: 0x04000033 RID: 51
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000033")]
		internal ushort build;

		// Token: 0x04000034 RID: 52
		[FieldOffset(Offset = "0x36")]
		[Token(Token = "0x4000034")]
		internal ushort revision;

		// Token: 0x04000035 RID: 53
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000035")]
		internal ushort arch;

		// Token: 0x02000015 RID: 21
		[Token(Token = "0x2000015")]
		[CompilerGenerated]
		[UnsafeValueType]
		public struct <public_key_token>e__FixedBuffer
		{
			// Token: 0x04000036 RID: 54
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000036")]
			public byte FixedElementField;
		}
	}
}
