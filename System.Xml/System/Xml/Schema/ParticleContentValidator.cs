using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000182 RID: 386
	[Token(Token = "0x2000182")]
	internal sealed class ParticleContentValidator : ContentValidator
	{
		// Token: 0x06000FD3 RID: 4051 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FD3")]
		[Address(RVA = "0x1D0640", Offset = "0x1CFA40", VA = "0x101D0640")]
		public ParticleContentValidator(XmlSchemaContentType contentType)
		{
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FD4")]
		[Address(RVA = "0x1D05E0", Offset = "0x1CF9E0", VA = "0x101D05E0")]
		public ParticleContentValidator(XmlSchemaContentType contentType, bool enableUpaCheck)
		{
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FD5")]
		[Address(RVA = "0x1D0460", Offset = "0x1CF860", VA = "0x101D0460", Slot = "5")]
		public override void InitValidation(ValidationState context)
		{
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FD6")]
		[Address(RVA = "0x1D0590", Offset = "0x1CF990", VA = "0x101D0590", Slot = "6")]
		public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			return null;
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x000078F0 File Offset: 0x00005AF0
		[Token(Token = "0x6000FD7")]
		[Address(RVA = "0x1CFBE0", Offset = "0x1CEFE0", VA = "0x101CFBE0", Slot = "7")]
		public override bool CompleteValidation(ValidationState context)
		{
			return default(bool);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FD8")]
		[Address(RVA = "0x1D04E0", Offset = "0x1CF8E0", VA = "0x101D04E0")]
		public void Start()
		{
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FD9")]
		[Address(RVA = "0x1D04B0", Offset = "0x1CF8B0", VA = "0x101D04B0")]
		public void OpenGroup()
		{
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FDA")]
		[Address(RVA = "0x1CF950", Offset = "0x1CED50", VA = "0x101CF950")]
		public void CloseGroup()
		{
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x00007908 File Offset: 0x00005B08
		[Token(Token = "0x6000FDB")]
		[Address(RVA = "0x1CFC30", Offset = "0x1CF030", VA = "0x101CFC30")]
		public bool Exists(XmlQualifiedName name)
		{
			return default(bool);
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FDC")]
		[Address(RVA = "0x1CEBF0", Offset = "0x1CDFF0", VA = "0x101CEBF0")]
		public void AddName(XmlQualifiedName name, object particle)
		{
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FDD")]
		[Address(RVA = "0x1CEC80", Offset = "0x1CE080", VA = "0x101CEC80")]
		public void AddNamespaceList(NamespaceList namespaceList, object particle)
		{
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FDE")]
		[Address(RVA = "0x1CEA70", Offset = "0x1CDE70", VA = "0x101CEA70")]
		private void AddLeafNode(SyntaxTreeNode node)
		{
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FDF")]
		[Address(RVA = "0x1CE9A0", Offset = "0x1CDDA0", VA = "0x101CE9A0")]
		public void AddChoice()
		{
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FE0")]
		[Address(RVA = "0x1CEDA0", Offset = "0x1CE1A0", VA = "0x101CEDA0")]
		public void AddSequence()
		{
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FE1")]
		[Address(RVA = "0x1CEE70", Offset = "0x1CE270", VA = "0x101CEE70")]
		public void AddStar()
		{
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FE2")]
		[Address(RVA = "0x1CED00", Offset = "0x1CE100", VA = "0x101CED00")]
		public void AddPlus()
		{
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FE3")]
		[Address(RVA = "0x1CED50", Offset = "0x1CE150", VA = "0x101CED50")]
		public void AddQMark()
		{
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FE4")]
		[Address(RVA = "0x1CEB40", Offset = "0x1CDF40", VA = "0x101CEB40")]
		public void AddLeafRange(decimal min, decimal max)
		{
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FE5")]
		[Address(RVA = "0x1CFA90", Offset = "0x1CEE90", VA = "0x101CFA90")]
		private void Closure(InteriorNode node)
		{
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FE6")]
		[Address(RVA = "0x1CFC60", Offset = "0x1CF060", VA = "0x101CFC60")]
		public ContentValidator Finish(bool useDFA)
		{
			return null;
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FE7")]
		[Address(RVA = "0x1CF310", Offset = "0x1CE710", VA = "0x101CF310")]
		private BitSet[] CalculateTotalFollowposForRangeNodes(BitSet firstpos, BitSet[] followpos, out BitSet posWithRangeTerminals)
		{
			return null;
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FE8")]
		[Address(RVA = "0x1CF5A0", Offset = "0x1CE9A0", VA = "0x101CF5A0")]
		private void CheckCMUPAWithLeafRangeNodes(BitSet curpos)
		{
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FE9")]
		[Address(RVA = "0x1D02A0", Offset = "0x1CF6A0", VA = "0x101D02A0")]
		private BitSet GetApplicableMinMaxFollowPos(BitSet curpos, BitSet posWithRangeTerminals, BitSet[] minmaxFollowPos)
		{
			return null;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FEA")]
		[Address(RVA = "0x1CF8B0", Offset = "0x1CECB0", VA = "0x101CF8B0")]
		private void CheckUniqueParticleAttribution(BitSet firstpos, BitSet[] followpos)
		{
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000FEB")]
		[Address(RVA = "0x1CF6F0", Offset = "0x1CEAF0", VA = "0x101CF6F0")]
		private void CheckUniqueParticleAttribution(BitSet curpos)
		{
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FEC")]
		[Address(RVA = "0x1CEEC0", Offset = "0x1CE2C0", VA = "0x101CEEC0")]
		private int[][] BuildTransitionTable(BitSet firstpos, BitSet[] followpos, int endMarkerPos)
		{
			return null;
		}

		// Token: 0x0400081A RID: 2074
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400081A")]
		private SymbolsDictionary symbols;

		// Token: 0x0400081B RID: 2075
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400081B")]
		private Positions positions;

		// Token: 0x0400081C RID: 2076
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400081C")]
		private Stack stack;

		// Token: 0x0400081D RID: 2077
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400081D")]
		private SyntaxTreeNode contentNode;

		// Token: 0x0400081E RID: 2078
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400081E")]
		private bool isPartial;

		// Token: 0x0400081F RID: 2079
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400081F")]
		private int minMaxNodesCount;

		// Token: 0x04000820 RID: 2080
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000820")]
		private bool enableUpaCheck;
	}
}
