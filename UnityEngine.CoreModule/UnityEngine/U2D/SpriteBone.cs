using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.U2D
{
	// Token: 0x020000F5 RID: 245
	[Token(Token = "0x20000F5")]
	[RequiredByNativeCode]
	[NativeType]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x20C80", Offset = "0x20080")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x20C80", Offset = "0x20080")]
	[Attribute(Name = "NativeTypeAttribute", RVA = "0x20C80", Offset = "0x20080")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x20C80", Offset = "0x20080")]
	[Serializable]
	public struct SpriteBone
	{
		// Token: 0x040003E5 RID: 997
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003E5")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x20D90", Offset = "0x20190")]
		private string m_Name;

		// Token: 0x040003E6 RID: 998
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40003E6")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x20E20", Offset = "0x20220")]
		private Vector3 m_Position;

		// Token: 0x040003E7 RID: 999
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003E7")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x20F10", Offset = "0x20310")]
		private Quaternion m_Rotation;

		// Token: 0x040003E8 RID: 1000
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003E8")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x20FA0", Offset = "0x203A0")]
		private float m_Length;

		// Token: 0x040003E9 RID: 1001
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40003E9")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x21120", Offset = "0x20520")]
		private int m_ParentId;
	}
}
