using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000117 RID: 279
	[Token(Token = "0x2000117")]
	[AttributeUsage(AttributeTargets.Class)]
	internal class XmlTypeConvertorAttribute : Attribute
	{
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000C9F RID: 3231 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000349")]
		public string Method
		{
			[Token(Token = "0x6000C9E")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000C9F")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CA0")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public XmlTypeConvertorAttribute(string method)
		{
		}

		// Token: 0x040006A4 RID: 1700
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006A4")]
		[CompilerGenerated]
		private string <Method>k__BackingField;
	}
}
