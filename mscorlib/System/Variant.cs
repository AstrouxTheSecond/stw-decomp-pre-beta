using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020001A6 RID: 422
	[Token(Token = "0x20001A6")]
	[StructLayout(2)]
	internal struct Variant
	{
		// Token: 0x06000FBD RID: 4029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FBD")]
		[Address(RVA = "0xFF9EA0", Offset = "0xFF92A0", VA = "0x10FF9EA0")]
		public void Clear()
		{
		}

		// Token: 0x04000870 RID: 2160
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000870")]
		public short vt;

		// Token: 0x04000871 RID: 2161
		[Cpp2IlInjected.FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000871")]
		public ushort wReserved1;

		// Token: 0x04000872 RID: 2162
		[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000872")]
		public ushort wReserved2;

		// Token: 0x04000873 RID: 2163
		[Cpp2IlInjected.FieldOffset(Offset = "0x6")]
		[Token(Token = "0x4000873")]
		public ushort wReserved3;

		// Token: 0x04000874 RID: 2164
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000874")]
		public long llVal;

		// Token: 0x04000875 RID: 2165
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000875")]
		public int lVal;

		// Token: 0x04000876 RID: 2166
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000876")]
		public byte bVal;

		// Token: 0x04000877 RID: 2167
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000877")]
		public short iVal;

		// Token: 0x04000878 RID: 2168
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000878")]
		public float fltVal;

		// Token: 0x04000879 RID: 2169
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000879")]
		public double dblVal;

		// Token: 0x0400087A RID: 2170
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400087A")]
		public short boolVal;

		// Token: 0x0400087B RID: 2171
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400087B")]
		public IntPtr bstrVal;

		// Token: 0x0400087C RID: 2172
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400087C")]
		public sbyte cVal;

		// Token: 0x0400087D RID: 2173
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400087D")]
		public ushort uiVal;

		// Token: 0x0400087E RID: 2174
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400087E")]
		public uint ulVal;

		// Token: 0x0400087F RID: 2175
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400087F")]
		public ulong ullVal;

		// Token: 0x04000880 RID: 2176
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000880")]
		public int intVal;

		// Token: 0x04000881 RID: 2177
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000881")]
		public uint uintVal;

		// Token: 0x04000882 RID: 2178
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000882")]
		public IntPtr pdispVal;

		// Token: 0x04000883 RID: 2179
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000883")]
		public BRECORD bRecord;
	}
}
