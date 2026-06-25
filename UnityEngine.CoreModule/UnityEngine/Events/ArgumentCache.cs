using System;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x0200011F RID: 287
	[Token(Token = "0x200011F")]
	[Serializable]
	internal class ArgumentCache : ISerializationCallbackReceiver
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700018C")]
		public Object unityObjectArgument
		{
			[Token(Token = "0x600075B")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700018D")]
		public string unityObjectArgumentAssemblyTypeName
		{
			[Token(Token = "0x600075C")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x00006030 File Offset: 0x00004230
		[Token(Token = "0x1700018E")]
		public int intArgument
		{
			[Token(Token = "0x600075D")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00006048 File Offset: 0x00004248
		[Token(Token = "0x1700018F")]
		public float floatArgument
		{
			[Token(Token = "0x600075E")]
			[Address(RVA = "0x48D9B0", Offset = "0x48CDB0", VA = "0x1048D9B0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000190")]
		public string stringArgument
		{
			[Token(Token = "0x600075F")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00006060 File Offset: 0x00004260
		[Token(Token = "0x17000191")]
		public bool boolArgument
		{
			[Token(Token = "0x6000760")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000761")]
		[Address(RVA = "0xA8ADE0", Offset = "0xA8A1E0", VA = "0x10A8ADE0")]
		private void TidyAssemblyTypeName()
		{
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000762")]
		[Address(RVA = "0xA8ADD0", Offset = "0xA8A1D0", VA = "0x10A8ADD0", Slot = "4")]
		public void OnBeforeSerialize()
		{
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000763")]
		[Address(RVA = "0xA8ADD0", Offset = "0xA8A1D0", VA = "0x10A8ADD0", Slot = "5")]
		public void OnAfterDeserialize()
		{
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000764")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ArgumentCache()
		{
		}

		// Token: 0x04000441 RID: 1089
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000441")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x23FC0", Offset = "0x233C0")]
		private Object m_ObjectArgument;

		// Token: 0x04000442 RID: 1090
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000442")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x240F0", Offset = "0x234F0")]
		private string m_ObjectArgumentAssemblyTypeName;

		// Token: 0x04000443 RID: 1091
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000443")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24240", Offset = "0x23640")]
		private int m_IntArgument;

		// Token: 0x04000444 RID: 1092
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000444")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x242B0", Offset = "0x236B0")]
		private float m_FloatArgument;

		// Token: 0x04000445 RID: 1093
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000445")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24380", Offset = "0x23780")]
		private string m_StringArgument;

		// Token: 0x04000446 RID: 1094
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000446")]
		[SerializeField]
		private bool m_BoolArgument;
	}
}
