using System;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	internal static class RuntimeStructs
	{
		// Token: 0x0200000E RID: 14
		[Token(Token = "0x200000E")]
		internal struct RemoteClass
		{
			// Token: 0x04000008 RID: 8
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000008")]
			internal IntPtr default_vtable;

			// Token: 0x04000009 RID: 9
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000009")]
			internal IntPtr xdomain_vtable;

			// Token: 0x0400000A RID: 10
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400000A")]
			internal unsafe RuntimeStructs.MonoClass* proxy_class;

			// Token: 0x0400000B RID: 11
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400000B")]
			internal IntPtr proxy_class_name;

			// Token: 0x0400000C RID: 12
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400000C")]
			internal uint interface_count;
		}

		// Token: 0x0200000F RID: 15
		[Token(Token = "0x200000F")]
		internal struct MonoClass
		{
		}

		// Token: 0x02000010 RID: 16
		[Token(Token = "0x2000010")]
		internal struct GenericParamInfo
		{
			// Token: 0x0400000D RID: 13
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400000D")]
			internal unsafe RuntimeStructs.MonoClass* pklass;

			// Token: 0x0400000E RID: 14
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400000E")]
			internal IntPtr name;

			// Token: 0x0400000F RID: 15
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400000F")]
			internal ushort flags;

			// Token: 0x04000010 RID: 16
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000010")]
			internal uint token;

			// Token: 0x04000011 RID: 17
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000011")]
			internal unsafe RuntimeStructs.MonoClass** constraints;
		}

		// Token: 0x02000011 RID: 17
		[Token(Token = "0x2000011")]
		internal struct GPtrArray
		{
			// Token: 0x04000012 RID: 18
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000012")]
			internal unsafe IntPtr* data;

			// Token: 0x04000013 RID: 19
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000013")]
			internal int len;
		}

		// Token: 0x02000012 RID: 18
		[Token(Token = "0x2000012")]
		private struct HandleStackMark
		{
			// Token: 0x04000014 RID: 20
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000014")]
			private int size;

			// Token: 0x04000015 RID: 21
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000015")]
			private int interior_size;

			// Token: 0x04000016 RID: 22
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000016")]
			private IntPtr chunk;
		}

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000013")]
		private struct MonoError
		{
			// Token: 0x04000017 RID: 23
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000017")]
			private ushort error_code;

			// Token: 0x04000018 RID: 24
			[FieldOffset(Offset = "0x2")]
			[Token(Token = "0x4000018")]
			private ushort hidden_0;

			// Token: 0x04000019 RID: 25
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000019")]
			private IntPtr hidden_1;

			// Token: 0x0400001A RID: 26
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400001A")]
			private IntPtr hidden_2;

			// Token: 0x0400001B RID: 27
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400001B")]
			private IntPtr hidden_3;

			// Token: 0x0400001C RID: 28
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400001C")]
			private IntPtr hidden_4;

			// Token: 0x0400001D RID: 29
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400001D")]
			private IntPtr hidden_5;

			// Token: 0x0400001E RID: 30
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400001E")]
			private IntPtr hidden_6;

			// Token: 0x0400001F RID: 31
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400001F")]
			private IntPtr hidden_7;

			// Token: 0x04000020 RID: 32
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000020")]
			private IntPtr hidden_8;

			// Token: 0x04000021 RID: 33
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000021")]
			private IntPtr hidden_11;

			// Token: 0x04000022 RID: 34
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000022")]
			private IntPtr hidden_12;

			// Token: 0x04000023 RID: 35
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000023")]
			private IntPtr hidden_13;

			// Token: 0x04000024 RID: 36
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000024")]
			private IntPtr hidden_14;

			// Token: 0x04000025 RID: 37
			[FieldOffset(Offset = "0x34")]
			[Token(Token = "0x4000025")]
			private IntPtr hidden_15;

			// Token: 0x04000026 RID: 38
			[FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4000026")]
			private IntPtr hidden_16;

			// Token: 0x04000027 RID: 39
			[FieldOffset(Offset = "0x3C")]
			[Token(Token = "0x4000027")]
			private IntPtr hidden_17;

			// Token: 0x04000028 RID: 40
			[FieldOffset(Offset = "0x40")]
			[Token(Token = "0x4000028")]
			private IntPtr hidden_18;
		}
	}
}
