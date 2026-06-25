using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Networking
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3C810", Offset = "0x3BC10")]
	[StructLayout(0)]
	public class CertificateHandler
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x104EF20", Offset = "0x104E320", VA = "0x1104EF20")]
		[NativeMethod]
		private void Release()
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "4")]
		protected virtual bool ValidateCertificate(byte[] certificateData)
		{
			return default(bool);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x104EF50", Offset = "0x104E350", VA = "0x1104EF50")]
		[RequiredByNativeCode]
		internal bool ValidateCertificateNative(byte[] certificateData)
		{
			return default(bool);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x104EEB0", Offset = "0x104E2B0", VA = "0x1104EEB0", Slot = "5")]
		public void Dispose()
		{
		}

		// Token: 0x04000038 RID: 56
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000038")]
		[NonSerialized]
		internal IntPtr m_Ptr;
	}
}
