using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000B0 RID: 176
	[Token(Token = "0x20000B0")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x11320", Offset = "0x10720")]
	public class Behaviour : Component
	{
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x000050D0 File Offset: 0x000032D0
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000119")]
		[NativeProperty]
		[RequiredByNativeCode]
		public bool enabled
		{
			[Token(Token = "0x60004F0")]
			[Address(RVA = "0xA8C480", Offset = "0xA8B880", VA = "0x10A8C480")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60004F1")]
			[Address(RVA = "0xA8C4E0", Offset = "0xA8B8E0", VA = "0x10A8C4E0")]
			set
			{
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x000050E8 File Offset: 0x000032E8
		[Token(Token = "0x1700011A")]
		[NativeProperty]
		public bool isActiveAndEnabled
		{
			[Token(Token = "0x60004F2")]
			[Address(RVA = "0xA8C4B0", Offset = "0xA8B8B0", VA = "0x10A8C4B0")]
			[NativeMethod]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F3")]
		[Address(RVA = "0xA8C430", Offset = "0xA8B830", VA = "0x10A8C430")]
		public Behaviour()
		{
		}
	}
}
