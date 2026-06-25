using System;
using System.Security;
using Cpp2IlInjected;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000101 RID: 257
	[Token(Token = "0x2000101")]
	[Serializable]
	public abstract class PostProcessingModel
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x000EDD14 File Offset: 0x000EBF14
		// (set) Token: 0x06002BB3 RID: 11187 RVA: 0x000EDD28 File Offset: 0x000EBF28
		[Token(Token = "0x17000098")]
		public bool enabled
		{
			[Token(Token = "0x6002BB2")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return this.m_Enabled;
			}
			[Token(Token = "0x6002BB3")]
			[Address(RVA = "0xBF2910", Offset = "0xBF1D10", VA = "0x10BF2910")]
			set
			{
				this.m_Enabled = value;
			}
		}

		// Token: 0x06002BB4 RID: 11188
		[Token(Token = "0x6002BB4")]
		[Address(Slot = "4")]
		public abstract void POOJJKMDNOF();

		// Token: 0x06002BB5 RID: 11189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BB5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		public virtual void NFGKOLHFDLH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x000EDD3C File Offset: 0x000EBF3C
		[Token(Token = "0x6002BB6")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected PostProcessingModel()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x040005FF RID: 1535
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005FF")]
		[SerializeField]
		[Attribute(Name = "JCHPCLCPJNH", RVA = "0x35BE0", Offset = "0x34FE0")]
		private bool m_Enabled;
	}
}
