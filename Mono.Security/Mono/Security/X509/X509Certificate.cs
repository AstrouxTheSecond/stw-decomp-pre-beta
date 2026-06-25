using System;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	public class X509Certificate : ISerializable
	{
		// Token: 0x0600005F RID: 95 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x1061270", Offset = "0x1060670", VA = "0x11061270")]
		private void Parse(byte[] data)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x1061A00", Offset = "0x1060E00", VA = "0x11061A00")]
		public X509Certificate(byte[] data)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x1061110", Offset = "0x1060510", VA = "0x11061110")]
		private byte[] GetUnsignedBigInteger(byte[] integer)
		{
			return null;
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000017")]
		public DSA DSA
		{
			[Token(Token = "0x6000062")]
			[Address(RVA = "0x1061C50", Offset = "0x1061050", VA = "0x11061C50")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000063")]
			[Address(RVA = "0x10621D0", Offset = "0x10615D0", VA = "0x110621D0")]
			set
			{
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000018")]
		public virtual string IssuerName
		{
			[Token(Token = "0x6000064")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000019")]
		public virtual string KeyAlgorithm
		{
			[Token(Token = "0x6000065")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001A")]
		public virtual byte[] KeyAlgorithmParameters
		{
			[Token(Token = "0x6000066")]
			[Address(RVA = "0x1061EC0", Offset = "0x10612C0", VA = "0x11061EC0", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001B")]
		public virtual byte[] PublicKey
		{
			[Token(Token = "0x6000067")]
			[Address(RVA = "0x1061F30", Offset = "0x1061330", VA = "0x11061F30", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700001C")]
		public virtual RSA RSA
		{
			[Token(Token = "0x6000068")]
			[Address(RVA = "0x1061FA0", Offset = "0x10613A0", VA = "0x11061FA0", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000069")]
			[Address(RVA = "0x10621F0", Offset = "0x10615F0", VA = "0x110621F0", Slot = "10")]
			set
			{
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001D")]
		public virtual byte[] RawData
		{
			[Token(Token = "0x600006A")]
			[Address(RVA = "0x10620F0", Offset = "0x10614F0", VA = "0x110620F0", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001E")]
		public virtual byte[] SerialNumber
		{
			[Token(Token = "0x600006B")]
			[Address(RVA = "0x1062160", Offset = "0x1061560", VA = "0x11062160", Slot = "12")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001F")]
		public virtual string SignatureAlgorithm
		{
			[Token(Token = "0x600006C")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000020")]
		public virtual string SubjectName
		{
			[Token(Token = "0x600006D")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980", Slot = "14")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x17000021")]
		public virtual DateTime ValidFrom
		{
			[Token(Token = "0x600006E")]
			[Address(RVA = "0x6C9380", Offset = "0x6C8780", VA = "0x106C9380", Slot = "15")]
			get
			{
				return default(DateTime);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x17000022")]
		public virtual DateTime ValidUntil
		{
			[Token(Token = "0x600006F")]
			[Address(RVA = "0x546610", Offset = "0x545A10", VA = "0x10546610", Slot = "16")]
			get
			{
				return default(DateTime);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x17000023")]
		public int Version
		{
			[Token(Token = "0x6000070")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
		public ASN1 GetIssuerName()
		{
			return null;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
		public ASN1 GetSubjectName()
		{
			return null;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x10610C0", Offset = "0x10604C0", VA = "0x110610C0", Slot = "17")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000074")]
		[Address(RVA = "0x1061190", Offset = "0x1060590", VA = "0x11061190")]
		private static byte[] PEM(string type, byte[] data)
		{
			return null;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x10619C0", Offset = "0x1060DC0", VA = "0x110619C0")]
		static X509Certificate()
		{
		}

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400002D")]
		private ASN1 decoder;

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400002E")]
		private byte[] m_encodedcert;

		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002F")]
		private DateTime m_from;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000030")]
		private DateTime m_until;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000031")]
		private ASN1 issuer;

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000032")]
		private string m_issuername;

		// Token: 0x04000033 RID: 51
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000033")]
		private string m_keyalgo;

		// Token: 0x04000034 RID: 52
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000034")]
		private byte[] m_keyalgoparams;

		// Token: 0x04000035 RID: 53
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000035")]
		private ASN1 subject;

		// Token: 0x04000036 RID: 54
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000036")]
		private string m_subject;

		// Token: 0x04000037 RID: 55
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000037")]
		private byte[] m_publickey;

		// Token: 0x04000038 RID: 56
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000038")]
		private byte[] signature;

		// Token: 0x04000039 RID: 57
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000039")]
		private string m_signaturealgo;

		// Token: 0x0400003A RID: 58
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400003A")]
		private byte[] m_signaturealgoparams;

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400003B")]
		private RSA _rsa;

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400003C")]
		private DSA _dsa;

		// Token: 0x0400003D RID: 61
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400003D")]
		private int version;

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400003E")]
		private byte[] serialnumber;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400003F")]
		private byte[] issuerUniqueID;

		// Token: 0x04000040 RID: 64
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000040")]
		private byte[] subjectUniqueID;

		// Token: 0x04000041 RID: 65
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000041")]
		private X509ExtensionCollection extensions;

		// Token: 0x04000042 RID: 66
		[Token(Token = "0x4000042")]
		private static string encoding_error;
	}
}
