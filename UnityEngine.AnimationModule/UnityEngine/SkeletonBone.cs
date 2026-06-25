using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000F")]
	[RequiredByNativeCode]
	[NativeType]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E0C0", Offset = "0x2D4C0")]
	[Attribute(Name = "NativeTypeAttribute", RVA = "0x2E0C0", Offset = "0x2D4C0")]
	public struct SkeletonBone
	{
		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000024")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2E220", Offset = "0x2D620")]
		public string name;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000025")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2E250", Offset = "0x2D650")]
		internal string parentName;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000026")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2E350", Offset = "0x2D750")]
		public Vector3 position;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000027")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2E3E0", Offset = "0x2D7E0")]
		public Quaternion rotation;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000028")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2E560", Offset = "0x2D960")]
		public Vector3 scale;
	}
}
