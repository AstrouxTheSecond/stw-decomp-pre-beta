using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.PostProcessing
{
	// Token: 0x020000D6 RID: 214
	[Token(Token = "0x20000D6")]
	[Serializable]
	public class ColorGradingModel : PostProcessingModel
	{
		// Token: 0x060026BA RID: 9914 RVA: 0x000DE304 File Offset: 0x000DC504
		[Token(Token = "0x60026BA")]
		[Address(RVA = "0x814230", Offset = "0x813630", VA = "0x10814230")]
		public bool PEPIBMLCAAF()
		{
			return this.<isDirty>k__BackingField;
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x000DE318 File Offset: 0x000DC518
		[Token(Token = "0x60026BB")]
		[Address(RVA = "0xF19210", Offset = "0xF18610", VA = "0x10F19210")]
		internal void GHLKCINABOE(RenderTexture JEHJNPJOLCO)
		{
			this.<bakedLut>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026BC")]
		[Address(RVA = "0xF190C0", Offset = "0xF184C0", VA = "0x10F190C0")]
		public ColorGradingModel.Settings PJAGMIFCLDP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060026BD RID: 9917 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060026C2 RID: 9922 RVA: 0x000DE3B8 File Offset: 0x000DC5B8
		[Token(Token = "0x17000073")]
		public ColorGradingModel.Settings settings
		{
			[Token(Token = "0x60026BD")]
			[Address(RVA = "0xF190C0", Offset = "0xF184C0", VA = "0x10F190C0")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60026C2")]
			[Address(RVA = "0xF19650", Offset = "0xF18A50", VA = "0x10F19650")]
			set
			{
			}
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x000DE32C File Offset: 0x000DC52C
		[Token(Token = "0x60026BE")]
		[Address(RVA = "0xF194A0", Offset = "0xF188A0", VA = "0x10F194A0", Slot = "6")]
		public virtual void IBFDLGFLPNC()
		{
			float neutralWhiteClip = ColorGradingModel.TonemappingSettings.BNKBNDHLFMM().neutralWhiteClip;
			ColorGradingModel.ChannelMixerSettings defaultSettings = ColorGradingModel.ChannelMixerSettings.defaultSettings;
			Rect zero = Rect.zero;
			Rect zero2 = Rect.zero;
			Rect zero3 = Rect.zero;
			Rect zero4 = Rect.zero;
			Rect zero5 = Rect.zero;
			Rect zero6 = Rect.zero;
			ColorGradingModel.CurvesSettings curvesSettings = ColorGradingModel.CurvesSettings.FALJOKMJNGE();
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x000DE37C File Offset: 0x000DC57C
		[Token(Token = "0x60026BF")]
		[Address(RVA = "0x342250", Offset = "0x341650", VA = "0x10342250")]
		public RenderTexture DDGDDDMPLLK()
		{
			return this.<bakedLut>k__BackingField;
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x000DE390 File Offset: 0x000DC590
		[Token(Token = "0x60026C0")]
		[Address(RVA = "0xF19330", Offset = "0xF18730", VA = "0x10F19330", Slot = "5")]
		public override void NFGKOLHFDLH()
		{
			this.<isDirty>k__BackingField = true;
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x000DE3A4 File Offset: 0x000DC5A4
		[Token(Token = "0x60026C1")]
		[Address(RVA = "0xF191F0", Offset = "0xF185F0", VA = "0x10F191F0")]
		internal void BPDMDILKCMP(bool JEHJNPJOLCO)
		{
			this.<isDirty>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x000DE3C8 File Offset: 0x000DC5C8
		[Token(Token = "0x60026C3")]
		[Address(RVA = "0xF191F0", Offset = "0xF185F0", VA = "0x10F191F0")]
		internal void DCHFMPKBLCL(bool JEHJNPJOLCO)
		{
			this.<isDirty>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x000DE3DC File Offset: 0x000DC5DC
		[Token(Token = "0x60026C4")]
		[Address(RVA = "0xF196E0", Offset = "0xF18AE0", VA = "0x10F196E0")]
		public ColorGradingModel()
		{
			ColorGradingModel.Settings defaultSettings = ColorGradingModel.Settings.defaultSettings;
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x000DE3F0 File Offset: 0x000DC5F0
		[Token(Token = "0x60026C5")]
		[Address(RVA = "0x814230", Offset = "0x813630", VA = "0x10814230")]
		public bool CGBMHMDFBHN()
		{
			return this.<isDirty>k__BackingField;
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x000DE404 File Offset: 0x000DC604
		[Token(Token = "0x60026C6")]
		[Address(RVA = "0xF19340", Offset = "0xF18740", VA = "0x10F19340", Slot = "7")]
		public virtual void HAADCNKPGJB()
		{
			ColorGradingModel.Settings settings = ColorGradingModel.Settings.LMIDFDODAHN();
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026C7")]
		[Address(RVA = "0xF190C0", Offset = "0xF184C0", VA = "0x10F190C0")]
		public ColorGradingModel.Settings LCPDCAFNOIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x000DE418 File Offset: 0x000DC618
		[Token(Token = "0x60026C8")]
		[Address(RVA = "0xF19210", Offset = "0xF18610", VA = "0x10F19210")]
		internal void GACJBCFCPKG(RenderTexture JEHJNPJOLCO)
		{
			this.<bakedLut>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x000DE42C File Offset: 0x000DC62C
		[Token(Token = "0x60026C9")]
		[Address(RVA = "0x342250", Offset = "0x341650", VA = "0x10342250")]
		public RenderTexture CLGHNMBOCLF()
		{
			return this.<bakedLut>k__BackingField;
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x000DE440 File Offset: 0x000DC640
		[Token(Token = "0x60026CA")]
		[Address(RVA = "0xF18FC0", Offset = "0xF183C0", VA = "0x10F18FC0", Slot = "8")]
		public virtual void AKANIDCOPLP()
		{
			float neutralWhiteClip = ColorGradingModel.TonemappingSettings.EDDCBBDHAPP().neutralWhiteClip;
			ColorGradingModel.ChannelMixerSettings channelMixerSettings = ColorGradingModel.ChannelMixerSettings.DGDKOHDGJPP();
			ColorGradingModel.ColorWheelsSettings colorWheelsSettings = ColorGradingModel.ColorWheelsSettings.HLJPFCIEEGH();
			ColorGradingModel.CurvesSettings curvesSettings = ColorGradingModel.CurvesSettings.AAACLKMBDON();
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x000DE46C File Offset: 0x000DC66C
		[Token(Token = "0x60026CB")]
		[Address(RVA = "0xF19210", Offset = "0xF18610", VA = "0x10F19210")]
		internal void ELIELLOGONH(RenderTexture JEHJNPJOLCO)
		{
			this.<bakedLut>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x000DE480 File Offset: 0x000DC680
		[Token(Token = "0x60026CC")]
		[Address(RVA = "0xF191F0", Offset = "0xF185F0", VA = "0x10F191F0")]
		internal void ELGENGIPFIH(bool JEHJNPJOLCO)
		{
			this.<isDirty>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x000DE494 File Offset: 0x000DC694
		[Token(Token = "0x60026CD")]
		[Address(RVA = "0x342250", Offset = "0x341650", VA = "0x10342250")]
		public RenderTexture JEBGPOKMBML()
		{
			return this.<bakedLut>k__BackingField;
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x000DE4A8 File Offset: 0x000DC6A8
		[Token(Token = "0x60026CE")]
		[Address(RVA = "0x342250", Offset = "0x341650", VA = "0x10342250")]
		public RenderTexture AHFHNDOHPAD()
		{
			return this.<bakedLut>k__BackingField;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060026D1 RID: 9937 RVA: 0x000DE4E4 File Offset: 0x000DC6E4
		// (set) Token: 0x060026CF RID: 9935 RVA: 0x000DE4BC File Offset: 0x000DC6BC
		[Token(Token = "0x17000074")]
		public bool isDirty
		{
			[Token(Token = "0x60026D1")]
			[Address(RVA = "0x814230", Offset = "0x813630", VA = "0x10814230")]
			[CompilerGenerated]
			get
			{
				return this.<isDirty>k__BackingField;
			}
			[Token(Token = "0x60026CF")]
			[Address(RVA = "0xF191F0", Offset = "0xF185F0", VA = "0x10F191F0")]
			[CompilerGenerated]
			internal set
			{
				this.<isDirty>k__BackingField = value;
			}
		}

		// Token: 0x060026D0 RID: 9936 RVA: 0x000DE4D0 File Offset: 0x000DC6D0
		[Token(Token = "0x60026D0")]
		[Address(RVA = "0xF190E0", Offset = "0xF184E0", VA = "0x10F190E0", Slot = "9")]
		public virtual void BIDMALEOECC()
		{
			this.<isDirty>k__BackingField = false;
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060026EA RID: 9962 RVA: 0x000DE6D8 File Offset: 0x000DC8D8
		// (set) Token: 0x060026D2 RID: 9938 RVA: 0x000DE4F8 File Offset: 0x000DC6F8
		[Token(Token = "0x17000075")]
		public RenderTexture bakedLut
		{
			[Token(Token = "0x60026EA")]
			[Address(RVA = "0x342250", Offset = "0x341650", VA = "0x10342250")]
			[CompilerGenerated]
			get
			{
				return this.<bakedLut>k__BackingField;
			}
			[Token(Token = "0x60026D2")]
			[Address(RVA = "0xF19210", Offset = "0xF18610", VA = "0x10F19210")]
			[CompilerGenerated]
			internal set
			{
				this.<bakedLut>k__BackingField = value;
			}
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x000DE50C File Offset: 0x000DC70C
		[Token(Token = "0x60026D3")]
		[Address(RVA = "0xF19340", Offset = "0xF18740", VA = "0x10F19340", Slot = "10")]
		public virtual void FHDPPNJBMIN()
		{
			ColorGradingModel.Settings settings = ColorGradingModel.Settings.LMIDFDODAHN();
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x000DE520 File Offset: 0x000DC720
		[Token(Token = "0x60026D4")]
		[Address(RVA = "0x814230", Offset = "0x813630", VA = "0x10814230")]
		public bool CLJMOFCFIAG()
		{
			return this.<isDirty>k__BackingField;
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x000DE534 File Offset: 0x000DC734
		[Token(Token = "0x60026D5")]
		[Address(RVA = "0xF19330", Offset = "0xF18730", VA = "0x10F19330", Slot = "11")]
		public virtual void JJAKNBDBMOP()
		{
			this.<isDirty>k__BackingField = true;
		}

		// Token: 0x060026D6 RID: 9942 RVA: 0x000DE548 File Offset: 0x000DC748
		[Token(Token = "0x60026D6")]
		[Address(RVA = "0xF19650", Offset = "0xF18A50", VA = "0x10F19650")]
		public void JHHMCFANPEB(ColorGradingModel.Settings JEHJNPJOLCO)
		{
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x000DE558 File Offset: 0x000DC758
		[Token(Token = "0x60026D7")]
		[Address(RVA = "0xF191F0", Offset = "0xF185F0", VA = "0x10F191F0")]
		internal void FIPOLBNIGHE(bool JEHJNPJOLCO)
		{
			this.<isDirty>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x000DE56C File Offset: 0x000DC76C
		[Token(Token = "0x60026D8")]
		[Address(RVA = "0xF19230", Offset = "0xF18630", VA = "0x10F19230", Slot = "12")]
		public virtual void EKCFAJLFIII()
		{
			float neutralWhiteClip = ColorGradingModel.TonemappingSettings.LMIDFDODAHN().neutralWhiteClip;
			ColorGradingModel.ChannelMixerSettings channelMixerSettings = ColorGradingModel.ChannelMixerSettings.MBJKJABMACA();
			ColorGradingModel.ColorWheelsSettings colorWheelsSettings = ColorGradingModel.ColorWheelsSettings.HLJPFCIEEGH();
			ColorGradingModel.CurvesSettings curvesSettings = ColorGradingModel.CurvesSettings.FALJOKMJNGE();
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x000DE598 File Offset: 0x000DC798
		[Token(Token = "0x60026D9")]
		[Address(RVA = "0xF19210", Offset = "0xF18610", VA = "0x10F19210")]
		internal void CEODPPLJJHA(RenderTexture JEHJNPJOLCO)
		{
			this.<bakedLut>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026DA")]
		[Address(RVA = "0xF190C0", Offset = "0xF184C0", VA = "0x10F190C0")]
		public ColorGradingModel.Settings BDAJPFBPEON()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x000DE5AC File Offset: 0x000DC7AC
		[Token(Token = "0x60026DB")]
		[Address(RVA = "0xF18D30", Offset = "0xF18130", VA = "0x10F18D30", Slot = "13")]
		public virtual void ACCHPILLOPE()
		{
			float neutralWhiteClip = ColorGradingModel.TonemappingSettings.BIOHLECJHEJ().neutralWhiteClip;
			Rect zero = Rect.zero;
			Rect zero2 = Rect.zero;
			Rect zero3 = Rect.zero;
			Rect zero4 = Rect.zero;
			Rect zero5 = Rect.zero;
			Rect zero6 = Rect.zero;
			ColorGradingModel.CurvesSettings curvesSettings = ColorGradingModel.CurvesSettings.HDLJJNCAGED();
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x000DE5F8 File Offset: 0x000DC7F8
		[Token(Token = "0x60026DC")]
		[Address(RVA = "0xF19680", Offset = "0xF18A80", VA = "0x10F19680", Slot = "4")]
		public override void POOJJKMDNOF()
		{
			ColorGradingModel.Settings defaultSettings = ColorGradingModel.Settings.defaultSettings;
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x000DE60C File Offset: 0x000DC80C
		[Token(Token = "0x60026DD")]
		[Address(RVA = "0x814230", Offset = "0x813630", VA = "0x10814230")]
		public bool AKNGFBNHFBH()
		{
			return this.<isDirty>k__BackingField;
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x000DE620 File Offset: 0x000DC820
		[Token(Token = "0x60026DE")]
		[Address(RVA = "0x342250", Offset = "0x341650", VA = "0x10342250")]
		public RenderTexture BAMEKMDHOJF()
		{
			return this.<bakedLut>k__BackingField;
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x000DE634 File Offset: 0x000DC834
		[Token(Token = "0x60026DF")]
		[Address(RVA = "0xF191F0", Offset = "0xF185F0", VA = "0x10F191F0")]
		internal void GLIPAOKFAIJ(bool JEHJNPJOLCO)
		{
			this.<isDirty>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x000DE648 File Offset: 0x000DC848
		[Token(Token = "0x60026E0")]
		[Address(RVA = "0xF190E0", Offset = "0xF184E0", VA = "0x10F190E0", Slot = "14")]
		public virtual void CMDFKNAJFFM()
		{
			this.<isDirty>k__BackingField = false;
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x000DE65C File Offset: 0x000DC85C
		[Token(Token = "0x60026E1")]
		[Address(RVA = "0xF191F0", Offset = "0xF185F0", VA = "0x10F191F0")]
		internal void LNCDEEPADME(bool JEHJNPJOLCO)
		{
			this.<isDirty>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E2")]
		[Address(RVA = "0xF190C0", Offset = "0xF184C0", VA = "0x10F190C0")]
		public ColorGradingModel.Settings MOILHICFGDN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x000DE670 File Offset: 0x000DC870
		[Token(Token = "0x60026E3")]
		[Address(RVA = "0x342250", Offset = "0x341650", VA = "0x10342250")]
		public RenderTexture PLGILHDMJON()
		{
			return this.<bakedLut>k__BackingField;
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x000DE684 File Offset: 0x000DC884
		[Token(Token = "0x60026E4")]
		[Address(RVA = "0xF191F0", Offset = "0xF185F0", VA = "0x10F191F0")]
		internal void DJNIFEDJLFD(bool JEHJNPJOLCO)
		{
			this.<isDirty>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x000DE698 File Offset: 0x000DC898
		[Token(Token = "0x60026E5")]
		[Address(RVA = "0xF193A0", Offset = "0xF187A0", VA = "0x10F193A0", Slot = "15")]
		public virtual void HJJJKCIHLLF()
		{
			float neutralWhiteClip = ColorGradingModel.TonemappingSettings.ENJKLOMPOOG().neutralWhiteClip;
			ColorGradingModel.ChannelMixerSettings channelMixerSettings = ColorGradingModel.ChannelMixerSettings.MBJKJABMACA();
			ColorGradingModel.ColorWheelsSettings colorWheelsSettings = ColorGradingModel.ColorWheelsSettings.HLJPFCIEEGH();
			ColorGradingModel.CurvesSettings curvesSettings = ColorGradingModel.CurvesSettings.MFFHDHLBJLI();
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E6")]
		[Address(RVA = "0xF190C0", Offset = "0xF184C0", VA = "0x10F190C0")]
		public ColorGradingModel.Settings GCBFLEIINPM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x000DE6C4 File Offset: 0x000DC8C4
		[Token(Token = "0x60026E7")]
		[Address(RVA = "0xF19210", Offset = "0xF18610", VA = "0x10F19210")]
		internal void HHPFJKDJFMA(RenderTexture JEHJNPJOLCO)
		{
			this.<bakedLut>k__BackingField = JEHJNPJOLCO;
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E8")]
		[Address(RVA = "0xF190C0", Offset = "0xF184C0", VA = "0x10F190C0")]
		public ColorGradingModel.Settings JEIJBNJGOHL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E9")]
		[Address(RVA = "0xF190C0", Offset = "0xF184C0", VA = "0x10F190C0")]
		public ColorGradingModel.Settings CIKEFOPHJCL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x000DE6EC File Offset: 0x000DC8EC
		[Token(Token = "0x60026EB")]
		[Address(RVA = "0x814230", Offset = "0x813630", VA = "0x10814230")]
		public bool OAPBNFJPPAO()
		{
			return this.<isDirty>k__BackingField;
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x000DE700 File Offset: 0x000DC900
		[Token(Token = "0x60026EC")]
		[Address(RVA = "0xF19330", Offset = "0xF18730", VA = "0x10F19330", Slot = "16")]
		public virtual void EKKIFAJOLEL()
		{
			this.<isDirty>k__BackingField = true;
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000DE714 File Offset: 0x000DC914
		[Token(Token = "0x60026ED")]
		[Address(RVA = "0x814230", Offset = "0x813630", VA = "0x10814230")]
		public bool DKBEMKMPLMO()
		{
			return this.<isDirty>k__BackingField;
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000DE728 File Offset: 0x000DC928
		[Token(Token = "0x60026EE")]
		[Address(RVA = "0xF190F0", Offset = "0xF184F0", VA = "0x10F190F0", Slot = "17")]
		public virtual void BNHPICKEOAK()
		{
			float neutralWhiteClip = ColorGradingModel.TonemappingSettings.LMIDFDODAHN().neutralWhiteClip;
			ColorGradingModel.ChannelMixerSettings channelMixerSettings = ColorGradingModel.ChannelMixerSettings.MBJKJABMACA();
			ColorGradingModel.ColorWheelsSettings colorWheelsSettings = ColorGradingModel.ColorWheelsSettings.MIMAONODNBC();
			ColorGradingModel.CurvesSettings curvesSettings = ColorGradingModel.CurvesSettings.BMNHJOEENPG();
		}

		// Token: 0x04000558 RID: 1368
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000558")]
		[SerializeField]
		private ColorGradingModel.Settings m_Settings;

		// Token: 0x04000559 RID: 1369
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x4000559")]
		[CompilerGenerated]
		private bool <isDirty>k__BackingField;

		// Token: 0x0400055A RID: 1370
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x400055A")]
		[CompilerGenerated]
		private RenderTexture <bakedLut>k__BackingField;

		// Token: 0x020000D7 RID: 215
		[Token(Token = "0x20000D7")]
		public enum HDMCJNBFJFD
		{
			// Token: 0x0400055C RID: 1372
			[Token(Token = "0x400055C")]
			None,
			// Token: 0x0400055D RID: 1373
			[Token(Token = "0x400055D")]
			ACES,
			// Token: 0x0400055E RID: 1374
			[Token(Token = "0x400055E")]
			Neutral
		}

		// Token: 0x020000D8 RID: 216
		[Token(Token = "0x20000D8")]
		[Serializable]
		public struct TonemappingSettings
		{
			// Token: 0x060026EF RID: 9967 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026EF")]
			[Address(RVA = "0xBF6C10", Offset = "0xBF6010", VA = "0x10BF6C10")]
			public static ColorGradingModel.TonemappingSettings BACFKIEJKGO()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026F0 RID: 9968 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026F0")]
			[Address(RVA = "0xBF6D10", Offset = "0xBF6110", VA = "0x10BF6D10")]
			public static ColorGradingModel.TonemappingSettings CGFCPLLPNHM()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026F1 RID: 9969 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026F1")]
			[Address(RVA = "0xBF7310", Offset = "0xBF6710", VA = "0x10BF7310")]
			public static ColorGradingModel.TonemappingSettings NBIGBEMKAJB()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026F2 RID: 9970 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026F2")]
			[Address(RVA = "0xBF70D0", Offset = "0xBF64D0", VA = "0x10BF70D0")]
			public static ColorGradingModel.TonemappingSettings IKGHGHKDDCB()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026F3 RID: 9971 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026F3")]
			[Address(RVA = "0xBF6B50", Offset = "0xBF5F50", VA = "0x10BF6B50")]
			public static ColorGradingModel.TonemappingSettings AAACLKMBDON()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026F4 RID: 9972 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026F4")]
			[Address(RVA = "0xBF6C90", Offset = "0xBF6090", VA = "0x10BF6C90")]
			public static ColorGradingModel.TonemappingSettings BMNHJOEENPG()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026F5 RID: 9973 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026F5")]
			[Address(RVA = "0xBF7150", Offset = "0xBF6550", VA = "0x10BF7150")]
			public static ColorGradingModel.TonemappingSettings LCLLPJPMKJI()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026F6 RID: 9974 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026F6")]
			[Address(RVA = "0xBF7250", Offset = "0xBF6650", VA = "0x10BF7250")]
			public static ColorGradingModel.TonemappingSettings MFFHDHLBJLI()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026F7 RID: 9975 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026F7")]
			[Address(RVA = "0xBF6ED0", Offset = "0xBF62D0", VA = "0x10BF6ED0")]
			public static ColorGradingModel.TonemappingSettings FALJOKMJNGE()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026F8 RID: 9976 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026F8")]
			[Address(RVA = "0xBF6DD0", Offset = "0xBF61D0", VA = "0x10BF6DD0")]
			public static ColorGradingModel.TonemappingSettings EGLEMPGDMFE()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026F9 RID: 9977 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026F9")]
			[Address(RVA = "0xBF6B90", Offset = "0xBF5F90", VA = "0x10BF6B90")]
			public static ColorGradingModel.TonemappingSettings AIGMCBDJFLN()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026FA RID: 9978 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026FA")]
			[Address(RVA = "0xBF7090", Offset = "0xBF6490", VA = "0x10BF7090")]
			public static ColorGradingModel.TonemappingSettings IHMAAMAJJEB()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026FB RID: 9979 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026FB")]
			[Address(RVA = "0xBF6E50", Offset = "0xBF6250", VA = "0x10BF6E50")]
			public static ColorGradingModel.TonemappingSettings EJJGFECOPID()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026FC RID: 9980 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026FC")]
			[Address(RVA = "0xBF6CD0", Offset = "0xBF60D0", VA = "0x10BF6CD0")]
			public static ColorGradingModel.TonemappingSettings BNKBNDHLFMM()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026FD RID: 9981 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026FD")]
			[Address(RVA = "0xBF7390", Offset = "0xBF6790", VA = "0x10BF7390")]
			public static ColorGradingModel.TonemappingSettings NKNFIFFGGPI()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026FE RID: 9982 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026FE")]
			[Address(RVA = "0xBF7350", Offset = "0xBF6750", VA = "0x10BF7350")]
			public static ColorGradingModel.TonemappingSettings NGGEMNNCKMM()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x060026FF RID: 9983 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60026FF")]
			[Address(RVA = "0xBF7190", Offset = "0xBF6590", VA = "0x10BF7190")]
			public static ColorGradingModel.TonemappingSettings LMIDFDODAHN()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002700 RID: 9984 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002700")]
			[Address(RVA = "0xBF6C50", Offset = "0xBF6050", VA = "0x10BF6C50")]
			public static ColorGradingModel.TonemappingSettings BIOHLECJHEJ()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002701 RID: 9985 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002701")]
			[Address(RVA = "0xBF6F10", Offset = "0xBF6310", VA = "0x10BF6F10")]
			public static ColorGradingModel.TonemappingSettings FOAJJELMNJD()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002702 RID: 9986 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002702")]
			[Address(RVA = "0xBF6E90", Offset = "0xBF6290", VA = "0x10BF6E90")]
			public static ColorGradingModel.TonemappingSettings ENJKLOMPOOG()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002703 RID: 9987 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002703")]
			[Address(RVA = "0xBF7290", Offset = "0xBF6690", VA = "0x10BF7290")]
			public static ColorGradingModel.TonemappingSettings MIEJMAGKHCA()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06002704 RID: 9988 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000076")]
			public static ColorGradingModel.TonemappingSettings defaultSettings
			{
				[Token(Token = "0x6002704")]
				[Address(RVA = "0xBF7450", Offset = "0xBF6850", VA = "0x10BF7450")]
				get
				{
					throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
				}
			}

			// Token: 0x06002705 RID: 9989 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002705")]
			[Address(RVA = "0xBF71D0", Offset = "0xBF65D0", VA = "0x10BF71D0")]
			public static ColorGradingModel.TonemappingSettings LPLAHDAIBJO()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002706 RID: 9990 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002706")]
			[Address(RVA = "0xBF7410", Offset = "0xBF6810", VA = "0x10BF7410")]
			public static ColorGradingModel.TonemappingSettings PMOLHGDDEPI()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002707 RID: 9991 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002707")]
			[Address(RVA = "0xBF6F90", Offset = "0xBF6390", VA = "0x10BF6F90")]
			public static ColorGradingModel.TonemappingSettings HDLJJNCAGED()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002708 RID: 9992 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002708")]
			[Address(RVA = "0xBF6BD0", Offset = "0xBF5FD0", VA = "0x10BF6BD0")]
			public static ColorGradingModel.TonemappingSettings APPBJPGGPHG()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002709 RID: 9993 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002709")]
			[Address(RVA = "0xBF6FD0", Offset = "0xBF63D0", VA = "0x10BF6FD0")]
			public static ColorGradingModel.TonemappingSettings HLJPFCIEEGH()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600270A RID: 9994 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600270A")]
			[Address(RVA = "0xBF6E10", Offset = "0xBF6210", VA = "0x10BF6E10")]
			public static ColorGradingModel.TonemappingSettings EICNNCEIEED()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600270B RID: 9995 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600270B")]
			[Address(RVA = "0xBF7110", Offset = "0xBF6510", VA = "0x10BF7110")]
			public static ColorGradingModel.TonemappingSettings JNFJFAHENFO()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600270C RID: 9996 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600270C")]
			[Address(RVA = "0xBF72D0", Offset = "0xBF66D0", VA = "0x10BF72D0")]
			public static ColorGradingModel.TonemappingSettings MIMAONODNBC()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600270D RID: 9997 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600270D")]
			[Address(RVA = "0xBF6D50", Offset = "0xBF6150", VA = "0x10BF6D50")]
			public static ColorGradingModel.TonemappingSettings DGDKOHDGJPP()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600270E RID: 9998 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600270E")]
			[Address(RVA = "0xBF7050", Offset = "0xBF6450", VA = "0x10BF7050")]
			public static ColorGradingModel.TonemappingSettings IHJEINEPHAC()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600270F RID: 9999 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600270F")]
			[Address(RVA = "0xBF7210", Offset = "0xBF6610", VA = "0x10BF7210")]
			public static ColorGradingModel.TonemappingSettings MBJKJABMACA()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002710 RID: 10000 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002710")]
			[Address(RVA = "0xBF6F50", Offset = "0xBF6350", VA = "0x10BF6F50")]
			public static ColorGradingModel.TonemappingSettings GACHEPJNNDK()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002711 RID: 10001 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002711")]
			[Address(RVA = "0xBF7010", Offset = "0xBF6410", VA = "0x10BF7010")]
			public static ColorGradingModel.TonemappingSettings HMBAKCBOLGK()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002712 RID: 10002 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002712")]
			[Address(RVA = "0xBF73D0", Offset = "0xBF67D0", VA = "0x10BF73D0")]
			public static ColorGradingModel.TonemappingSettings PJKCNPLBKNH()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002713 RID: 10003 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002713")]
			[Address(RVA = "0xBF6D90", Offset = "0xBF6190", VA = "0x10BF6D90")]
			public static ColorGradingModel.TonemappingSettings EDDCBBDHAPP()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0400055F RID: 1375
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400055F")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x2E320", Offset = "0x2D720")]
			public ColorGradingModel.HDMCJNBFJFD tonemapper;

			// Token: 0x04000560 RID: 1376
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000560")]
			[Attribute(Name = "RangeAttribute", RVA = "0x2E3B0", Offset = "0x2D7B0")]
			public float neutralBlackIn;

			// Token: 0x04000561 RID: 1377
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000561")]
			[Attribute(Name = "RangeAttribute", RVA = "0x2E530", Offset = "0x2D930")]
			public float neutralWhiteIn;

			// Token: 0x04000562 RID: 1378
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000562")]
			[Attribute(Name = "RangeAttribute", RVA = "0x2E5C0", Offset = "0x2D9C0")]
			public float neutralBlackOut;

			// Token: 0x04000563 RID: 1379
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000563")]
			[Attribute(Name = "RangeAttribute", RVA = "0x2E6C0", Offset = "0x2DAC0")]
			public float neutralWhiteOut;

			// Token: 0x04000564 RID: 1380
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000564")]
			[Attribute(Name = "RangeAttribute", RVA = "0x2E720", Offset = "0x2DB20")]
			public float neutralWhiteLevel;

			// Token: 0x04000565 RID: 1381
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000565")]
			[Attribute(Name = "RangeAttribute", RVA = "0x26D00", Offset = "0x26100")]
			public float neutralWhiteClip;
		}

		// Token: 0x020000D9 RID: 217
		[Token(Token = "0x20000D9")]
		[Serializable]
		public struct BasicSettings
		{
			// Token: 0x06002714 RID: 10004 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002714")]
			[Address(RVA = "0xF14180", Offset = "0xF13580", VA = "0x10F14180")]
			public static ColorGradingModel.BasicSettings NGGEMNNCKMM()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002715 RID: 10005 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002715")]
			[Address(RVA = "0xF14200", Offset = "0xF13600", VA = "0x10F14200")]
			public static ColorGradingModel.BasicSettings PJKCNPLBKNH()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002716 RID: 10006 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002716")]
			[Address(RVA = "0xF13C00", Offset = "0xF13000", VA = "0x10F13C00")]
			public static ColorGradingModel.BasicSettings EJJGFECOPID()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002717 RID: 10007 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002717")]
			[Address(RVA = "0xF13900", Offset = "0xF12D00", VA = "0x10F13900")]
			public static ColorGradingModel.BasicSettings APPBJPGGPHG()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002718 RID: 10008 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002718")]
			[Address(RVA = "0xF13A40", Offset = "0xF12E40", VA = "0x10F13A40")]
			public static ColorGradingModel.BasicSettings CGFCPLLPNHM()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002719 RID: 10009 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002719")]
			[Address(RVA = "0xF13940", Offset = "0xF12D40", VA = "0x10F13940")]
			public static ColorGradingModel.BasicSettings BACFKIEJKGO()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600271A RID: 10010 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600271A")]
			[Address(RVA = "0xF13E80", Offset = "0xF13280", VA = "0x10F13E80")]
			public static ColorGradingModel.BasicSettings IKGHGHKDDCB()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600271B RID: 10011 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600271B")]
			[Address(RVA = "0xF13880", Offset = "0xF12C80", VA = "0x10F13880")]
			public static ColorGradingModel.BasicSettings AAACLKMBDON()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600271C RID: 10012 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600271C")]
			[Address(RVA = "0xF13B40", Offset = "0xF12F40", VA = "0x10F13B40")]
			public static ColorGradingModel.BasicSettings EDDCBBDHAPP()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600271D RID: 10013 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600271D")]
			[Address(RVA = "0xF13AC0", Offset = "0xF12EC0", VA = "0x10F13AC0")]
			public static ColorGradingModel.BasicSettings DGDKOHDGJPP()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600271E RID: 10014 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600271E")]
			[Address(RVA = "0xF14100", Offset = "0xF13500", VA = "0x10F14100")]
			public static ColorGradingModel.BasicSettings MNIHPLNKJBC()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600271F RID: 10015 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600271F")]
			[Address(RVA = "0xF14240", Offset = "0xF13640", VA = "0x10F14240")]
			public static ColorGradingModel.BasicSettings PMOLHGDDEPI()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002720 RID: 10016 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002720")]
			[Address(RVA = "0xF13A00", Offset = "0xF12E00", VA = "0x10F13A00")]
			public static ColorGradingModel.BasicSettings BNKBNDHLFMM()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002721 RID: 10017 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002721")]
			[Address(RVA = "0xF13980", Offset = "0xF12D80", VA = "0x10F13980")]
			public static ColorGradingModel.BasicSettings BIOHLECJHEJ()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002722 RID: 10018 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002722")]
			[Address(RVA = "0xF13E40", Offset = "0xF13240", VA = "0x10F13E40")]
			public static ColorGradingModel.BasicSettings IHMAAMAJJEB()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002723 RID: 10019 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002723")]
			[Address(RVA = "0xF139C0", Offset = "0xF12DC0", VA = "0x10F139C0")]
			public static ColorGradingModel.BasicSettings BMNHJOEENPG()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002724 RID: 10020 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002724")]
			[Address(RVA = "0xF14040", Offset = "0xF13440", VA = "0x10F14040")]
			public static ColorGradingModel.BasicSettings MFFHDHLBJLI()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002725 RID: 10021 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002725")]
			[Address(RVA = "0xF13B80", Offset = "0xF12F80", VA = "0x10F13B80")]
			public static ColorGradingModel.BasicSettings EGLEMPGDMFE()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002726 RID: 10022 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002726")]
			[Address(RVA = "0xF13D40", Offset = "0xF13140", VA = "0x10F13D40")]
			public static ColorGradingModel.BasicSettings HDLJJNCAGED()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002727 RID: 10023 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002727")]
			[Address(RVA = "0xF13D00", Offset = "0xF13100", VA = "0x10F13D00")]
			public static ColorGradingModel.BasicSettings GACHEPJNNDK()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x06002728 RID: 10024 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000077")]
			public static ColorGradingModel.BasicSettings defaultSettings
			{
				[Token(Token = "0x6002728")]
				[Address(RVA = "0xF14280", Offset = "0xF13680", VA = "0x10F14280")]
				get
				{
					throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
				}
			}

			// Token: 0x06002729 RID: 10025 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002729")]
			[Address(RVA = "0xF140C0", Offset = "0xF134C0", VA = "0x10F140C0")]
			public static ColorGradingModel.BasicSettings MIMAONODNBC()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600272A RID: 10026 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600272A")]
			[Address(RVA = "0xF13A80", Offset = "0xF12E80", VA = "0x10F13A80")]
			public static ColorGradingModel.BasicSettings DCFDAEGLMDL()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600272B RID: 10027 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600272B")]
			[Address(RVA = "0xF13F40", Offset = "0xF13340", VA = "0x10F13F40")]
			public static ColorGradingModel.BasicSettings LCLLPJPMKJI()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600272C RID: 10028 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600272C")]
			[Address(RVA = "0xF14000", Offset = "0xF13400", VA = "0x10F14000")]
			public static ColorGradingModel.BasicSettings MBJKJABMACA()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600272D RID: 10029 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600272D")]
			[Address(RVA = "0xF141C0", Offset = "0xF135C0", VA = "0x10F141C0")]
			public static ColorGradingModel.BasicSettings NKNFIFFGGPI()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600272E RID: 10030 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600272E")]
			[Address(RVA = "0xF13BC0", Offset = "0xF12FC0", VA = "0x10F13BC0")]
			public static ColorGradingModel.BasicSettings EICNNCEIEED()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600272F RID: 10031 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600272F")]
			[Address(RVA = "0xF13B00", Offset = "0xF12F00", VA = "0x10F13B00")]
			public static ColorGradingModel.BasicSettings DODCDCMHBIC()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002730 RID: 10032 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002730")]
			[Address(RVA = "0xF13D80", Offset = "0xF13180", VA = "0x10F13D80")]
			public static ColorGradingModel.BasicSettings HLJPFCIEEGH()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002731 RID: 10033 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002731")]
			[Address(RVA = "0xF13C40", Offset = "0xF13040", VA = "0x10F13C40")]
			public static ColorGradingModel.BasicSettings ENJKLOMPOOG()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002732 RID: 10034 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002732")]
			[Address(RVA = "0xF14140", Offset = "0xF13540", VA = "0x10F14140")]
			public static ColorGradingModel.BasicSettings NBIGBEMKAJB()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002733 RID: 10035 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002733")]
			[Address(RVA = "0xF13FC0", Offset = "0xF133C0", VA = "0x10F13FC0")]
			public static ColorGradingModel.BasicSettings LPLAHDAIBJO()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002734 RID: 10036 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002734")]
			[Address(RVA = "0xF13DC0", Offset = "0xF131C0", VA = "0x10F13DC0")]
			public static ColorGradingModel.BasicSettings HMBAKCBOLGK()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002735 RID: 10037 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002735")]
			[Address(RVA = "0xF14080", Offset = "0xF13480", VA = "0x10F14080")]
			public static ColorGradingModel.BasicSettings MIEJMAGKHCA()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002736 RID: 10038 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002736")]
			[Address(RVA = "0xF138C0", Offset = "0xF12CC0", VA = "0x10F138C0")]
			public static ColorGradingModel.BasicSettings AIGMCBDJFLN()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002737 RID: 10039 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002737")]
			[Address(RVA = "0xF13F00", Offset = "0xF13300", VA = "0x10F13F00")]
			public static ColorGradingModel.BasicSettings JNNGPKMIFJC()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002738 RID: 10040 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002738")]
			[Address(RVA = "0xF13EC0", Offset = "0xF132C0", VA = "0x10F13EC0")]
			public static ColorGradingModel.BasicSettings JNFJFAHENFO()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06002739 RID: 10041 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002739")]
			[Address(RVA = "0xF13F80", Offset = "0xF13380", VA = "0x10F13F80")]
			public static ColorGradingModel.BasicSettings LMIDFDODAHN()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600273A RID: 10042 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600273A")]
			[Address(RVA = "0xF13C80", Offset = "0xF13080", VA = "0x10F13C80")]
			public static ColorGradingModel.BasicSettings FALJOKMJNGE()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600273B RID: 10043 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600273B")]
			[Address(RVA = "0xF13E00", Offset = "0xF13200", VA = "0x10F13E00")]
			public static ColorGradingModel.BasicSettings IHJEINEPHAC()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x0600273C RID: 10044 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600273C")]
			[Address(RVA = "0xF13CC0", Offset = "0xF130C0", VA = "0x10F13CC0")]
			public static ColorGradingModel.BasicSettings FOAJJELMNJD()
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x04000566 RID: 1382
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000566")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x2E8D0", Offset = "0x2DCD0")]
			public float postExposure;

			// Token: 0x04000567 RID: 1383
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000567")]
			[Attribute(Name = "RangeAttribute", RVA = "0x2E930", Offset = "0x2DD30")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x2E930", Offset = "0x2DD30")]
			public float temperature;

			// Token: 0x04000568 RID: 1384
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000568")]
			[Attribute(Name = "RangeAttribute", RVA = "0x2EB00", Offset = "0x2DF00")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x2EB00", Offset = "0x2DF00")]
			public float tint;

			// Token: 0x04000569 RID: 1385
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000569")]
			[Attribute(Name = "RangeAttribute", RVA = "0x2EBF0", Offset = "0x2DFF0")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x2EBF0", Offset = "0x2DFF0")]
			public float hueShift;

			// Token: 0x0400056A RID: 1386
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400056A")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x2ECA0", Offset = "0x2E0A0")]
			[Attribute(Name = "RangeAttribute", RVA = "0x2ECA0", Offset = "0x2E0A0")]
			public float saturation;

			// Token: 0x0400056B RID: 1387
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400056B")]
			[Attribute(Name = "RangeAttribute", RVA = "0x2ED90", Offset = "0x2E190")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x2ED90", Offset = "0x2E190")]
			public float contrast;
		}

		// Token: 0x020000DA RID: 218
		[Token(Token = "0x20000DA")]
		[Serializable]
		public struct ChannelMixerSettings
		{
			// Token: 0x0600273D RID: 10045 RVA: 0x000DE754 File Offset: 0x000DC954
			[Token(Token = "0x600273D")]
			[Address(RVA = "0xF15790", Offset = "0xF14B90", VA = "0x10F15790")]
			public static ColorGradingModel.ChannelMixerSettings NBIGBEMKAJB()
			{
			}

			// Token: 0x0600273E RID: 10046 RVA: 0x000DE768 File Offset: 0x000DC968
			[Token(Token = "0x600273E")]
			[Address(RVA = "0xF14E90", Offset = "0xF14290", VA = "0x10F14E90")]
			public static ColorGradingModel.ChannelMixerSettings FALJOKMJNGE()
			{
			}

			// Token: 0x0600273F RID: 10047 RVA: 0x000DE77C File Offset: 0x000DC97C
			[Token(Token = "0x600273F")]
			[Address(RVA = "0xF14A90", Offset = "0xF13E90", VA = "0x10F14A90")]
			public static ColorGradingModel.ChannelMixerSettings BMNHJOEENPG()
			{
			}

			// Token: 0x06002740 RID: 10048 RVA: 0x000DE790 File Offset: 0x000DC990
			[Token(Token = "0x6002740")]
			[Address(RVA = "0xF14990", Offset = "0xF13D90", VA = "0x10F14990")]
			public static ColorGradingModel.ChannelMixerSettings AAACLKMBDON()
			{
			}

			// Token: 0x06002741 RID: 10049 RVA: 0x000DE7A4 File Offset: 0x000DC9A4
			[Token(Token = "0x6002741")]
			[Address(RVA = "0xF15590", Offset = "0xF14990", VA = "0x10F15590")]
			public static ColorGradingModel.ChannelMixerSettings MBJKJABMACA()
			{
			}

			// Token: 0x06002742 RID: 10050 RVA: 0x000DE7B8 File Offset: 0x000DC9B8
			[Token(Token = "0x6002742")]
			[Address(RVA = "0xF15690", Offset = "0xF14A90", VA = "0x10F15690")]
			public static ColorGradingModel.ChannelMixerSettings MFFHDHLBJLI()
			{
			}

			// Token: 0x06002743 RID: 10051 RVA: 0x000DE7CC File Offset: 0x000DC9CC
			[Token(Token = "0x6002743")]
			[Address(RVA = "0xF15290", Offset = "0xF14690", VA = "0x10F15290")]
			public static ColorGradingModel.ChannelMixerSettings HMBAKCBOLGK()
			{
			}

			// Token: 0x06002744 RID: 10052 RVA: 0x000DE7E0 File Offset: 0x000DC9E0
			[Token(Token = "0x6002744")]
			[Address(RVA = "0xF14B90", Offset = "0xF13F90", VA = "0x10F14B90")]
			public static ColorGradingModel.ChannelMixerSettings CGFCPLLPNHM()
			{
			}

			// Token: 0x06002745 RID: 10053 RVA: 0x000DE7F4 File Offset: 0x000DC9F4
			[Token(Token = "0x6002745")]
			[Address(RVA = "0xF14C90", Offset = "0xF14090", VA = "0x10F14C90")]
			public static ColorGradingModel.ChannelMixerSettings DGDKOHDGJPP()
			{
			}

			// Token: 0x06002746 RID: 10054 RVA: 0x000DE808 File Offset: 0x000DCA08
			[Token(Token = "0x6002746")]
			[Address(RVA = "0xF15490", Offset = "0xF14890", VA = "0x10F15490")]
			public static ColorGradingModel.ChannelMixerSettings LPLAHDAIBJO()
			{
			}

			// Token: 0x06002747 RID: 10055 RVA: 0x000DE81C File Offset: 0x000DCA1C
			[Token(Token = "0x6002747")]
			[Address(RVA = "0xF14F90", Offset = "0xF14390", VA = "0x10F14F90")]
			public static ColorGradingModel.ChannelMixerSettings FOAJJELMNJD()
			{
			}

			// Token: 0x06002748 RID: 10056 RVA: 0x000DE830 File Offset: 0x000DCA30
			[Token(Token = "0x6002748")]
			[Address(RVA = "0xF15190", Offset = "0xF14590", VA = "0x10F15190")]
			public static ColorGradingModel.ChannelMixerSettings HLJPFCIEEGH()
			{
			}

			// Token: 0x06002749 RID: 10057 RVA: 0x000DE844 File Offset: 0x000DCA44
			[Token(Token = "0x6002749")]
			[Address(RVA = "0xF15090", Offset = "0xF14490", VA = "0x10F15090")]
			public static ColorGradingModel.ChannelMixerSettings HDLJJNCAGED()
			{
			}

			// Token: 0x0600274A RID: 10058 RVA: 0x000DE858 File Offset: 0x000DCA58
			[Token(Token = "0x600274A")]
			[Address(RVA = "0xF14D90", Offset = "0xF14190", VA = "0x10F14D90")]
			public static ColorGradingModel.ChannelMixerSettings EGLEMPGDMFE()
			{
			}

			// Token: 0x0600274B RID: 10059 RVA: 0x000DE86C File Offset: 0x000DCA6C
			[Token(Token = "0x600274B")]
			[Address(RVA = "0xF15890", Offset = "0xF14C90", VA = "0x10F15890")]
			public static ColorGradingModel.ChannelMixerSettings PMOLHGDDEPI()
			{
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x0600274C RID: 10060 RVA: 0x000DE880 File Offset: 0x000DCA80
			[Token(Token = "0x17000078")]
			public static ColorGradingModel.ChannelMixerSettings defaultSettings
			{
				[Token(Token = "0x600274C")]
				[Address(RVA = "0xF15990", Offset = "0xF14D90", VA = "0x10F15990")]
				get
				{
				}
			}

			// Token: 0x0600274D RID: 10061 RVA: 0x000DE894 File Offset: 0x000DCA94
			[Token(Token = "0x600274D")]
			[Address(RVA = "0xF15390", Offset = "0xF14790", VA = "0x10F15390")]
			public static ColorGradingModel.ChannelMixerSettings IHJEINEPHAC()
			{
			}

			// Token: 0x0400056C RID: 1388
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400056C")]
			public Vector3 red;

			// Token: 0x0400056D RID: 1389
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400056D")]
			public Vector3 green;

			// Token: 0x0400056E RID: 1390
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400056E")]
			public Vector3 blue;

			// Token: 0x0400056F RID: 1391
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x400056F")]
			[HideInInspector]
			public int currentEditingChannel;
		}

		// Token: 0x020000DB RID: 219
		[Token(Token = "0x20000DB")]
		[Serializable]
		public struct LogWheelsSettings
		{
			// Token: 0x0600274E RID: 10062 RVA: 0x000DE8A8 File Offset: 0x000DCAA8
			[Token(Token = "0x600274E")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings AAACLKMBDON()
			{
				/*
An exception occurred when decompiling this method (0600274E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::AAACLKMBDON()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600274F RID: 10063 RVA: 0x000DE8C8 File Offset: 0x000DCAC8
			[Token(Token = "0x600274F")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings EGLEMPGDMFE()
			{
				/*
An exception occurred when decompiling this method (0600274F)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::EGLEMPGDMFE()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002750 RID: 10064 RVA: 0x000DE8E8 File Offset: 0x000DCAE8
			[Token(Token = "0x6002750")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings NGGEMNNCKMM()
			{
				/*
An exception occurred when decompiling this method (06002750)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::NGGEMNNCKMM()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002751 RID: 10065 RVA: 0x000DE908 File Offset: 0x000DCB08
			[Token(Token = "0x6002751")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings LPLAHDAIBJO()
			{
				/*
An exception occurred when decompiling this method (06002751)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::LPLAHDAIBJO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002752 RID: 10066 RVA: 0x000DE928 File Offset: 0x000DCB28
			[Token(Token = "0x6002752")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings HDLJJNCAGED()
			{
				/*
An exception occurred when decompiling this method (06002752)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::HDLJJNCAGED()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002753 RID: 10067 RVA: 0x000DE948 File Offset: 0x000DCB48
			[Token(Token = "0x6002753")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings FALJOKMJNGE()
			{
				/*
An exception occurred when decompiling this method (06002753)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::FALJOKMJNGE()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002754 RID: 10068 RVA: 0x000DE968 File Offset: 0x000DCB68
			[Token(Token = "0x6002754")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings IHJEINEPHAC()
			{
				/*
An exception occurred when decompiling this method (06002754)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::IHJEINEPHAC()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002755 RID: 10069 RVA: 0x000DE988 File Offset: 0x000DCB88
			[Token(Token = "0x6002755")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings PMOLHGDDEPI()
			{
				/*
An exception occurred when decompiling this method (06002755)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::PMOLHGDDEPI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002756 RID: 10070 RVA: 0x000DE9A8 File Offset: 0x000DCBA8
			[Token(Token = "0x6002756")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings DGDKOHDGJPP()
			{
				/*
An exception occurred when decompiling this method (06002756)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::DGDKOHDGJPP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002757 RID: 10071 RVA: 0x000DE9C8 File Offset: 0x000DCBC8
			[Token(Token = "0x6002757")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings BMNHJOEENPG()
			{
				/*
An exception occurred when decompiling this method (06002757)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::BMNHJOEENPG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002758 RID: 10072 RVA: 0x000DE9E8 File Offset: 0x000DCBE8
			[Token(Token = "0x6002758")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings HMBAKCBOLGK()
			{
				/*
An exception occurred when decompiling this method (06002758)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::HMBAKCBOLGK()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x06002759 RID: 10073 RVA: 0x000DEA08 File Offset: 0x000DCC08
			[Token(Token = "0x17000079")]
			public static ColorGradingModel.LogWheelsSettings defaultSettings
			{
				[Token(Token = "0x6002759")]
				[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
				get
				{
					/*
An exception occurred when decompiling this method (06002759)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::get_defaultSettings()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
				}
			}

			// Token: 0x0600275A RID: 10074 RVA: 0x000DEA28 File Offset: 0x000DCC28
			[Token(Token = "0x600275A")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings HLJPFCIEEGH()
			{
				/*
An exception occurred when decompiling this method (0600275A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::HLJPFCIEEGH()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600275B RID: 10075 RVA: 0x000DEA48 File Offset: 0x000DCC48
			[Token(Token = "0x600275B")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings MIMAONODNBC()
			{
				/*
An exception occurred when decompiling this method (0600275B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::MIMAONODNBC()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600275C RID: 10076 RVA: 0x000DEA68 File Offset: 0x000DCC68
			[Token(Token = "0x600275C")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings FOAJJELMNJD()
			{
				/*
An exception occurred when decompiling this method (0600275C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::FOAJJELMNJD()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600275D RID: 10077 RVA: 0x000DEA88 File Offset: 0x000DCC88
			[Token(Token = "0x600275D")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings BIOHLECJHEJ()
			{
				/*
An exception occurred when decompiling this method (0600275D)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::BIOHLECJHEJ()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600275E RID: 10078 RVA: 0x000DEAA8 File Offset: 0x000DCCA8
			[Token(Token = "0x600275E")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings MFFHDHLBJLI()
			{
				/*
An exception occurred when decompiling this method (0600275E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::MFFHDHLBJLI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600275F RID: 10079 RVA: 0x000DEAC8 File Offset: 0x000DCCC8
			[Token(Token = "0x600275F")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings EJJGFECOPID()
			{
				/*
An exception occurred when decompiling this method (0600275F)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::EJJGFECOPID()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002760 RID: 10080 RVA: 0x000DEAE8 File Offset: 0x000DCCE8
			[Token(Token = "0x6002760")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings CGFCPLLPNHM()
			{
				/*
An exception occurred when decompiling this method (06002760)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::CGFCPLLPNHM()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002761 RID: 10081 RVA: 0x000DEB08 File Offset: 0x000DCD08
			[Token(Token = "0x6002761")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings NBIGBEMKAJB()
			{
				/*
An exception occurred when decompiling this method (06002761)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::NBIGBEMKAJB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002762 RID: 10082 RVA: 0x000DEB28 File Offset: 0x000DCD28
			[Token(Token = "0x6002762")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LogWheelsSettings MBJKJABMACA()
			{
				/*
An exception occurred when decompiling this method (06002762)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LogWheelsSettings::MBJKJABMACA()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x04000570 RID: 1392
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000570")]
			[Attribute(Name = "KBBONFJOFHG", RVA = "0x2EF00", Offset = "0x2E300")]
			public Color slope;

			// Token: 0x04000571 RID: 1393
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000571")]
			[Attribute(Name = "KBBONFJOFHG", RVA = "0x2EF90", Offset = "0x2E390")]
			public Color power;

			// Token: 0x04000572 RID: 1394
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000572")]
			[Attribute(Name = "KBBONFJOFHG", RVA = "0x30180", Offset = "0x2F580")]
			public Color offset;
		}

		// Token: 0x020000DC RID: 220
		[Token(Token = "0x20000DC")]
		[Serializable]
		public struct LinearWheelsSettings
		{
			// Token: 0x06002763 RID: 10083 RVA: 0x000DEB48 File Offset: 0x000DCD48
			[Token(Token = "0x6002763")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings MIMAONODNBC()
			{
				/*
An exception occurred when decompiling this method (06002763)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::MIMAONODNBC()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002764 RID: 10084 RVA: 0x000DEB68 File Offset: 0x000DCD68
			[Token(Token = "0x6002764")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings FALJOKMJNGE()
			{
				/*
An exception occurred when decompiling this method (06002764)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::FALJOKMJNGE()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002765 RID: 10085 RVA: 0x000DEB88 File Offset: 0x000DCD88
			[Token(Token = "0x6002765")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings CGFCPLLPNHM()
			{
				/*
An exception occurred when decompiling this method (06002765)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::CGFCPLLPNHM()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002766 RID: 10086 RVA: 0x000DEBA8 File Offset: 0x000DCDA8
			[Token(Token = "0x6002766")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings NGGEMNNCKMM()
			{
				/*
An exception occurred when decompiling this method (06002766)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::NGGEMNNCKMM()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002767 RID: 10087 RVA: 0x000DEBC8 File Offset: 0x000DCDC8
			[Token(Token = "0x6002767")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings AAACLKMBDON()
			{
				/*
An exception occurred when decompiling this method (06002767)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::AAACLKMBDON()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002768 RID: 10088 RVA: 0x000DEBE8 File Offset: 0x000DCDE8
			[Token(Token = "0x6002768")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings MIEJMAGKHCA()
			{
				/*
An exception occurred when decompiling this method (06002768)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::MIEJMAGKHCA()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002769 RID: 10089 RVA: 0x000DEC08 File Offset: 0x000DCE08
			[Token(Token = "0x6002769")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings BIOHLECJHEJ()
			{
				/*
An exception occurred when decompiling this method (06002769)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::BIOHLECJHEJ()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600276A RID: 10090 RVA: 0x000DEC28 File Offset: 0x000DCE28
			[Token(Token = "0x600276A")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings HMBAKCBOLGK()
			{
				/*
An exception occurred when decompiling this method (0600276A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::HMBAKCBOLGK()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600276B RID: 10091 RVA: 0x000DEC48 File Offset: 0x000DCE48
			[Token(Token = "0x600276B")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings PMOLHGDDEPI()
			{
				/*
An exception occurred when decompiling this method (0600276B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::PMOLHGDDEPI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600276C RID: 10092 RVA: 0x000DEC68 File Offset: 0x000DCE68
			[Token(Token = "0x600276C")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings NKNFIFFGGPI()
			{
				/*
An exception occurred when decompiling this method (0600276C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::NKNFIFFGGPI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600276D RID: 10093 RVA: 0x000DEC88 File Offset: 0x000DCE88
			[Token(Token = "0x600276D")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings LMIDFDODAHN()
			{
				/*
An exception occurred when decompiling this method (0600276D)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::LMIDFDODAHN()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600276E RID: 10094 RVA: 0x000DECA8 File Offset: 0x000DCEA8
			[Token(Token = "0x600276E")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings HDLJJNCAGED()
			{
				/*
An exception occurred when decompiling this method (0600276E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::HDLJJNCAGED()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600276F RID: 10095 RVA: 0x000DECC8 File Offset: 0x000DCEC8
			[Token(Token = "0x600276F")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings BNKBNDHLFMM()
			{
				/*
An exception occurred when decompiling this method (0600276F)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::BNKBNDHLFMM()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002770 RID: 10096 RVA: 0x000DECE8 File Offset: 0x000DCEE8
			[Token(Token = "0x6002770")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings GACHEPJNNDK()
			{
				/*
An exception occurred when decompiling this method (06002770)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::GACHEPJNNDK()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002771 RID: 10097 RVA: 0x000DED08 File Offset: 0x000DCF08
			[Token(Token = "0x6002771")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings BACFKIEJKGO()
			{
				/*
An exception occurred when decompiling this method (06002771)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::BACFKIEJKGO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002772 RID: 10098 RVA: 0x000DED28 File Offset: 0x000DCF28
			[Token(Token = "0x6002772")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings EJJGFECOPID()
			{
				/*
An exception occurred when decompiling this method (06002772)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::EJJGFECOPID()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002773 RID: 10099 RVA: 0x000DED48 File Offset: 0x000DCF48
			[Token(Token = "0x6002773")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings EDDCBBDHAPP()
			{
				/*
An exception occurred when decompiling this method (06002773)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::EDDCBBDHAPP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002774 RID: 10100 RVA: 0x000DED68 File Offset: 0x000DCF68
			[Token(Token = "0x6002774")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings EICNNCEIEED()
			{
				/*
An exception occurred when decompiling this method (06002774)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::EICNNCEIEED()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002775 RID: 10101 RVA: 0x000DED88 File Offset: 0x000DCF88
			[Token(Token = "0x6002775")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings IHJEINEPHAC()
			{
				/*
An exception occurred when decompiling this method (06002775)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::IHJEINEPHAC()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002776 RID: 10102 RVA: 0x000DEDA8 File Offset: 0x000DCFA8
			[Token(Token = "0x6002776")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings NBIGBEMKAJB()
			{
				/*
An exception occurred when decompiling this method (06002776)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::NBIGBEMKAJB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002777 RID: 10103 RVA: 0x000DEDC8 File Offset: 0x000DCFC8
			[Token(Token = "0x6002777")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings MFFHDHLBJLI()
			{
				/*
An exception occurred when decompiling this method (06002777)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::MFFHDHLBJLI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002778 RID: 10104 RVA: 0x000DEDE8 File Offset: 0x000DCFE8
			[Token(Token = "0x6002778")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings MBJKJABMACA()
			{
				/*
An exception occurred when decompiling this method (06002778)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::MBJKJABMACA()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002779 RID: 10105 RVA: 0x000DEE08 File Offset: 0x000DD008
			[Token(Token = "0x6002779")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings HLJPFCIEEGH()
			{
				/*
An exception occurred when decompiling this method (06002779)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::HLJPFCIEEGH()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600277A RID: 10106 RVA: 0x000DEE28 File Offset: 0x000DD028
			[Token(Token = "0x600277A")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings DGDKOHDGJPP()
			{
				/*
An exception occurred when decompiling this method (0600277A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::DGDKOHDGJPP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600277B RID: 10107 RVA: 0x000DEE48 File Offset: 0x000DD048
			[Token(Token = "0x600277B")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings JNFJFAHENFO()
			{
				/*
An exception occurred when decompiling this method (0600277B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::JNFJFAHENFO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600277C RID: 10108 RVA: 0x000DEE68 File Offset: 0x000DD068
			[Token(Token = "0x600277C")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings MNIHPLNKJBC()
			{
				/*
An exception occurred when decompiling this method (0600277C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::MNIHPLNKJBC()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600277D RID: 10109 RVA: 0x000DEE88 File Offset: 0x000DD088
			[Token(Token = "0x600277D")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings IKGHGHKDDCB()
			{
				/*
An exception occurred when decompiling this method (0600277D)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::IKGHGHKDDCB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600277E RID: 10110 RVA: 0x000DEEA8 File Offset: 0x000DD0A8
			[Token(Token = "0x600277E")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings PJKCNPLBKNH()
			{
				/*
An exception occurred when decompiling this method (0600277E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::PJKCNPLBKNH()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x0600277F RID: 10111 RVA: 0x000DEEC8 File Offset: 0x000DD0C8
			[Token(Token = "0x1700007A")]
			public static ColorGradingModel.LinearWheelsSettings defaultSettings
			{
				[Token(Token = "0x600277F")]
				[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
				get
				{
					/*
An exception occurred when decompiling this method (0600277F)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::get_defaultSettings()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
				}
			}

			// Token: 0x06002780 RID: 10112 RVA: 0x000DEEE8 File Offset: 0x000DD0E8
			[Token(Token = "0x6002780")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings EGLEMPGDMFE()
			{
				/*
An exception occurred when decompiling this method (06002780)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::EGLEMPGDMFE()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002781 RID: 10113 RVA: 0x000DEF08 File Offset: 0x000DD108
			[Token(Token = "0x6002781")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings LPLAHDAIBJO()
			{
				/*
An exception occurred when decompiling this method (06002781)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::LPLAHDAIBJO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002782 RID: 10114 RVA: 0x000DEF28 File Offset: 0x000DD128
			[Token(Token = "0x6002782")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings ENJKLOMPOOG()
			{
				/*
An exception occurred when decompiling this method (06002782)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::ENJKLOMPOOG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002783 RID: 10115 RVA: 0x000DEF48 File Offset: 0x000DD148
			[Token(Token = "0x6002783")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings IHMAAMAJJEB()
			{
				/*
An exception occurred when decompiling this method (06002783)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::IHMAAMAJJEB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002784 RID: 10116 RVA: 0x000DEF68 File Offset: 0x000DD168
			[Token(Token = "0x6002784")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings APPBJPGGPHG()
			{
				/*
An exception occurred when decompiling this method (06002784)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::APPBJPGGPHG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002785 RID: 10117 RVA: 0x000DEF88 File Offset: 0x000DD188
			[Token(Token = "0x6002785")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings FOAJJELMNJD()
			{
				/*
An exception occurred when decompiling this method (06002785)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::FOAJJELMNJD()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002786 RID: 10118 RVA: 0x000DEFA8 File Offset: 0x000DD1A8
			[Token(Token = "0x6002786")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings AIGMCBDJFLN()
			{
				/*
An exception occurred when decompiling this method (06002786)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::AIGMCBDJFLN()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002787 RID: 10119 RVA: 0x000DEFC8 File Offset: 0x000DD1C8
			[Token(Token = "0x6002787")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings BMNHJOEENPG()
			{
				/*
An exception occurred when decompiling this method (06002787)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::BMNHJOEENPG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002788 RID: 10120 RVA: 0x000DEFE8 File Offset: 0x000DD1E8
			[Token(Token = "0x6002788")]
			[Address(RVA = "0xF2B850", Offset = "0xF2AC50", VA = "0x10F2B850")]
			public static ColorGradingModel.LinearWheelsSettings LCLLPJPMKJI()
			{
				/*
An exception occurred when decompiling this method (06002788)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/LinearWheelsSettings::LCLLPJPMKJI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x04000573 RID: 1395
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000573")]
			[Attribute(Name = "KBBONFJOFHG", RVA = "0x301B0", Offset = "0x2F5B0")]
			public Color lift;

			// Token: 0x04000574 RID: 1396
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000574")]
			[Attribute(Name = "KBBONFJOFHG", RVA = "0x301E0", Offset = "0x2F5E0")]
			public Color gamma;

			// Token: 0x04000575 RID: 1397
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000575")]
			[Attribute(Name = "KBBONFJOFHG", RVA = "0x30210", Offset = "0x2F610")]
			public Color gain;
		}

		// Token: 0x020000DD RID: 221
		[Token(Token = "0x20000DD")]
		public enum LADEBNKOEJB
		{
			// Token: 0x04000577 RID: 1399
			[Token(Token = "0x4000577")]
			Linear,
			// Token: 0x04000578 RID: 1400
			[Token(Token = "0x4000578")]
			Log
		}

		// Token: 0x020000DE RID: 222
		[Token(Token = "0x20000DE")]
		[Serializable]
		public struct ColorWheelsSettings
		{
			// Token: 0x06002789 RID: 10121 RVA: 0x000DF008 File Offset: 0x000DD208
			[Token(Token = "0x6002789")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings HLJPFCIEEGH()
			{
				/*
An exception occurred when decompiling this method (06002789)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::HLJPFCIEEGH()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600278A RID: 10122 RVA: 0x000DF03C File Offset: 0x000DD23C
			[Token(Token = "0x600278A")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings MIMAONODNBC()
			{
				/*
An exception occurred when decompiling this method (0600278A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::MIMAONODNBC()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x0600278B RID: 10123 RVA: 0x000DF070 File Offset: 0x000DD270
			[Token(Token = "0x1700007B")]
			public static ColorGradingModel.ColorWheelsSettings defaultSettings
			{
				[Token(Token = "0x600278B")]
				[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
				get
				{
					/*
An exception occurred when decompiling this method (0600278B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::get_defaultSettings()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
				}
			}

			// Token: 0x0600278C RID: 10124 RVA: 0x000DF0A4 File Offset: 0x000DD2A4
			[Token(Token = "0x600278C")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings PJKCNPLBKNH()
			{
				/*
An exception occurred when decompiling this method (0600278C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::PJKCNPLBKNH()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600278D RID: 10125 RVA: 0x000DF0D8 File Offset: 0x000DD2D8
			[Token(Token = "0x600278D")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings AIGMCBDJFLN()
			{
				/*
An exception occurred when decompiling this method (0600278D)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::AIGMCBDJFLN()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600278E RID: 10126 RVA: 0x000DF10C File Offset: 0x000DD30C
			[Token(Token = "0x600278E")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings ENJKLOMPOOG()
			{
				/*
An exception occurred when decompiling this method (0600278E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::ENJKLOMPOOG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600278F RID: 10127 RVA: 0x000DF140 File Offset: 0x000DD340
			[Token(Token = "0x600278F")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings JNFJFAHENFO()
			{
				/*
An exception occurred when decompiling this method (0600278F)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::JNFJFAHENFO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002790 RID: 10128 RVA: 0x000DF174 File Offset: 0x000DD374
			[Token(Token = "0x6002790")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings FALJOKMJNGE()
			{
				/*
An exception occurred when decompiling this method (06002790)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::FALJOKMJNGE()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002791 RID: 10129 RVA: 0x000DF1A8 File Offset: 0x000DD3A8
			[Token(Token = "0x6002791")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings APPBJPGGPHG()
			{
				/*
An exception occurred when decompiling this method (06002791)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::APPBJPGGPHG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002792 RID: 10130 RVA: 0x000DF1DC File Offset: 0x000DD3DC
			[Token(Token = "0x6002792")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings IHJEINEPHAC()
			{
				/*
An exception occurred when decompiling this method (06002792)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::IHJEINEPHAC()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002793 RID: 10131 RVA: 0x000DF210 File Offset: 0x000DD410
			[Token(Token = "0x6002793")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings MIEJMAGKHCA()
			{
				/*
An exception occurred when decompiling this method (06002793)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::MIEJMAGKHCA()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002794 RID: 10132 RVA: 0x000DF244 File Offset: 0x000DD444
			[Token(Token = "0x6002794")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings EGLEMPGDMFE()
			{
				/*
An exception occurred when decompiling this method (06002794)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::EGLEMPGDMFE()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002795 RID: 10133 RVA: 0x000DF278 File Offset: 0x000DD478
			[Token(Token = "0x6002795")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings PMOLHGDDEPI()
			{
				/*
An exception occurred when decompiling this method (06002795)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::PMOLHGDDEPI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002796 RID: 10134 RVA: 0x000DF2AC File Offset: 0x000DD4AC
			[Token(Token = "0x6002796")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings AAACLKMBDON()
			{
				/*
An exception occurred when decompiling this method (06002796)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::AAACLKMBDON()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002797 RID: 10135 RVA: 0x000DF2E0 File Offset: 0x000DD4E0
			[Token(Token = "0x6002797")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings BMNHJOEENPG()
			{
				/*
An exception occurred when decompiling this method (06002797)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::BMNHJOEENPG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002798 RID: 10136 RVA: 0x000DF314 File Offset: 0x000DD514
			[Token(Token = "0x6002798")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings NBIGBEMKAJB()
			{
				/*
An exception occurred when decompiling this method (06002798)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::NBIGBEMKAJB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x06002799 RID: 10137 RVA: 0x000DF348 File Offset: 0x000DD548
			[Token(Token = "0x6002799")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings GACHEPJNNDK()
			{
				/*
An exception occurred when decompiling this method (06002799)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::GACHEPJNNDK()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600279A RID: 10138 RVA: 0x000DF37C File Offset: 0x000DD57C
			[Token(Token = "0x600279A")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings HMBAKCBOLGK()
			{
				/*
An exception occurred when decompiling this method (0600279A)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::HMBAKCBOLGK()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600279B RID: 10139 RVA: 0x000DF3B0 File Offset: 0x000DD5B0
			[Token(Token = "0x600279B")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings EDDCBBDHAPP()
			{
				/*
An exception occurred when decompiling this method (0600279B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::EDDCBBDHAPP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600279C RID: 10140 RVA: 0x000DF3E4 File Offset: 0x000DD5E4
			[Token(Token = "0x600279C")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings LMIDFDODAHN()
			{
				/*
An exception occurred when decompiling this method (0600279C)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::LMIDFDODAHN()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600279D RID: 10141 RVA: 0x000DF418 File Offset: 0x000DD618
			[Token(Token = "0x600279D")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings HDLJJNCAGED()
			{
				/*
An exception occurred when decompiling this method (0600279D)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::HDLJJNCAGED()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600279E RID: 10142 RVA: 0x000DF44C File Offset: 0x000DD64C
			[Token(Token = "0x600279E")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings FOAJJELMNJD()
			{
				/*
An exception occurred when decompiling this method (0600279E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::FOAJJELMNJD()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x0600279F RID: 10143 RVA: 0x000DF480 File Offset: 0x000DD680
			[Token(Token = "0x600279F")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings LPLAHDAIBJO()
			{
				/*
An exception occurred when decompiling this method (0600279F)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::LPLAHDAIBJO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027A0 RID: 10144 RVA: 0x000DF4B4 File Offset: 0x000DD6B4
			[Token(Token = "0x60027A0")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings CGFCPLLPNHM()
			{
				/*
An exception occurred when decompiling this method (060027A0)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::CGFCPLLPNHM()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027A1 RID: 10145 RVA: 0x000DF4E8 File Offset: 0x000DD6E8
			[Token(Token = "0x60027A1")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings EICNNCEIEED()
			{
				/*
An exception occurred when decompiling this method (060027A1)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::EICNNCEIEED()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027A2 RID: 10146 RVA: 0x000DF51C File Offset: 0x000DD71C
			[Token(Token = "0x60027A2")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings DGDKOHDGJPP()
			{
				/*
An exception occurred when decompiling this method (060027A2)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::DGDKOHDGJPP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027A3 RID: 10147 RVA: 0x000DF550 File Offset: 0x000DD750
			[Token(Token = "0x60027A3")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings BIOHLECJHEJ()
			{
				/*
An exception occurred when decompiling this method (060027A3)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::BIOHLECJHEJ()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027A4 RID: 10148 RVA: 0x000DF584 File Offset: 0x000DD784
			[Token(Token = "0x60027A4")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings IKGHGHKDDCB()
			{
				/*
An exception occurred when decompiling this method (060027A4)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::IKGHGHKDDCB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027A5 RID: 10149 RVA: 0x000DF5B8 File Offset: 0x000DD7B8
			[Token(Token = "0x60027A5")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings MFFHDHLBJLI()
			{
				/*
An exception occurred when decompiling this method (060027A5)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::MFFHDHLBJLI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027A6 RID: 10150 RVA: 0x000DF5EC File Offset: 0x000DD7EC
			[Token(Token = "0x60027A6")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings EJJGFECOPID()
			{
				/*
An exception occurred when decompiling this method (060027A6)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::EJJGFECOPID()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027A7 RID: 10151 RVA: 0x000DF620 File Offset: 0x000DD820
			[Token(Token = "0x60027A7")]
			[Address(RVA = "0xF197F0", Offset = "0xF18BF0", VA = "0x10F197F0")]
			public static ColorGradingModel.ColorWheelsSettings MBJKJABMACA()
			{
				/*
An exception occurred when decompiling this method (060027A7)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::MBJKJABMACA()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027A8 RID: 10152 RVA: 0x000DF654 File Offset: 0x000DD854
			[Token(Token = "0x60027A8")]
			[Address(RVA = "0xF19730", Offset = "0xF18B30", VA = "0x10F19730")]
			public static ColorGradingModel.ColorWheelsSettings NGGEMNNCKMM()
			{
				/*
An exception occurred when decompiling this method (060027A8)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings UnityEngine.PostProcessing.ColorGradingModel/ColorWheelsSettings::NGGEMNNCKMM()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:Rect(var_0_05, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_1_0B, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_2_11, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_17, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_1D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_24, callgetter:Rect(Rect::get_zero)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x04000579 RID: 1401
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000579")]
			public ColorGradingModel.LADEBNKOEJB mode;

			// Token: 0x0400057A RID: 1402
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400057A")]
			[GBIHNNKAEDH]
			public ColorGradingModel.LogWheelsSettings log;

			// Token: 0x0400057B RID: 1403
			[FieldOffset(Offset = "0x34")]
			[Token(Token = "0x400057B")]
			[GBIHNNKAEDH]
			public ColorGradingModel.LinearWheelsSettings linear;
		}

		// Token: 0x020000DF RID: 223
		[Token(Token = "0x20000DF")]
		[Serializable]
		public struct CurvesSettings
		{
			// Token: 0x060027A9 RID: 10153 RVA: 0x000DF688 File Offset: 0x000DD888
			[Token(Token = "0x60027A9")]
			[Address(RVA = "0xF198B0", Offset = "0xF18CB0", VA = "0x10F198B0")]
			public static ColorGradingModel.CurvesSettings AAACLKMBDON()
			{
				Keyframe[] array = new Keyframe[5];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1978f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[2];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 560f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[6];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 285f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[5];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1548f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 6f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 336f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1820f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 812f;
					colorGradingCurve8.m_Loop = true;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027AA RID: 10154 RVA: 0x000DF90C File Offset: 0x000DDB0C
			[Token(Token = "0x60027AA")]
			[Address(RVA = "0xF25930", Offset = "0xF24D30", VA = "0x10F25930")]
			public static ColorGradingModel.CurvesSettings LPLAHDAIBJO()
			{
				Keyframe[] array = new Keyframe[7];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1156f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[1];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1800f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[0];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1961f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[1];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 35f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1094f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 1107f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1661f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1029f;
					colorGradingCurve8.m_Loop = true;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027AB RID: 10155 RVA: 0x000DFB90 File Offset: 0x000DDD90
			[Token(Token = "0x60027AB")]
			[Address(RVA = "0xF29670", Offset = "0xF28A70", VA = "0x10F29670")]
			public static ColorGradingModel.CurvesSettings PJKCNPLBKNH()
			{
				Keyframe[] array = new Keyframe[7];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1698f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[1];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 227f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[8];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 446f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[6];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1345f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1721f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 1387f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1157f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 776f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027AC RID: 10156 RVA: 0x000DFE14 File Offset: 0x000DE014
			[Token(Token = "0x60027AC")]
			[Address(RVA = "0xF29F30", Offset = "0xF29330", VA = "0x10F29F30")]
			public static ColorGradingModel.CurvesSettings PMOLHGDDEPI()
			{
				Keyframe[] array = new Keyframe[2];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1851f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[1];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1287f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[7];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 704f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[8];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 439f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 820f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 349f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 84f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1434f;
					colorGradingCurve8.m_Loop = true;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027AD RID: 10157 RVA: 0x000E009C File Offset: 0x000DE29C
			[Token(Token = "0x60027AD")]
			[Address(RVA = "0xF261F0", Offset = "0xF255F0", VA = "0x10F261F0")]
			public static ColorGradingModel.CurvesSettings MBJKJABMACA()
			{
				Keyframe[] array = new Keyframe[0];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 155f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[7];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1213f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[0];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1768f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[6];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 327f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1810f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 224f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1545f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 818f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027AE RID: 10158 RVA: 0x000E0320 File Offset: 0x000DE520
			[Token(Token = "0x60027AE")]
			[Address(RVA = "0xF20A70", Offset = "0xF1FE70", VA = "0x10F20A70")]
			public static ColorGradingModel.CurvesSettings FOAJJELMNJD()
			{
				Keyframe[] array = new Keyframe[3];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 624f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[0];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1459f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[5];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 365f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[1];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 599f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1508f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 1990f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 767f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 71f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027AF RID: 10159 RVA: 0x000E05A4 File Offset: 0x000DE7A4
			[Token(Token = "0x60027AF")]
			[Address(RVA = "0xF23630", Offset = "0xF22A30", VA = "0x10F23630")]
			public static ColorGradingModel.CurvesSettings IHJEINEPHAC()
			{
				Keyframe[] array = new Keyframe[4];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1791f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[6];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 331f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[8];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 121f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[4];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 393f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1854f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 530f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1695f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 733f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027B0 RID: 10160 RVA: 0x000E0828 File Offset: 0x000DEA28
			[Token(Token = "0x60027B0")]
			[Address(RVA = "0xF1C470", Offset = "0xF1B870", VA = "0x10F1C470")]
			public static ColorGradingModel.CurvesSettings CGFCPLLPNHM()
			{
				Keyframe[] array = new Keyframe[4];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 758f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[4];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1566f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[3];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 202f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[6];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 71f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1328f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 451f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 970f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1029f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027B1 RID: 10161 RVA: 0x000E0AB0 File Offset: 0x000DECB0
			[Token(Token = "0x60027B1")]
			[Address(RVA = "0xF1D5F0", Offset = "0xF1C9F0", VA = "0x10F1D5F0")]
			public static ColorGradingModel.CurvesSettings EDDCBBDHAPP()
			{
				Keyframe[] array = new Keyframe[0];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 846f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[3];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 513f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[7];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 855f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[4];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1377f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 465f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 65f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 460f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 762f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027B2 RID: 10162 RVA: 0x000E0D34 File Offset: 0x000DEF34
			[Token(Token = "0x60027B2")]
			[Address(RVA = "0xF28DB0", Offset = "0xF281B0", VA = "0x10F28DB0")]
			public static ColorGradingModel.CurvesSettings NGGEMNNCKMM()
			{
				Keyframe[] array = new Keyframe[1];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1696f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[3];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1160f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[2];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1731f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[8];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 392f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 161f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 834f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 238f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 589f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027B3 RID: 10163 RVA: 0x000E0FB8 File Offset: 0x000DF1B8
			[Token(Token = "0x60027B3")]
			[Address(RVA = "0xF1B2F0", Offset = "0xF1A6F0", VA = "0x10F1B2F0")]
			public static ColorGradingModel.CurvesSettings BIOHLECJHEJ()
			{
				Keyframe[] array = new Keyframe[6];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 275f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[4];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1112f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[1];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 929f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[5];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1197f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1106f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 1132f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1092f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1631f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027B4 RID: 10164 RVA: 0x000E123C File Offset: 0x000DF43C
			[Token(Token = "0x60027B4")]
			[Address(RVA = "0xF224B0", Offset = "0xF218B0", VA = "0x10F224B0")]
			public static ColorGradingModel.CurvesSettings HLJPFCIEEGH()
			{
				Keyframe[] array = new Keyframe[5];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 338f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[2];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 805f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[2];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1416f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[4];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1553f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1658f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 955f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1281f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1612f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027B5 RID: 10165 RVA: 0x000E14C0 File Offset: 0x000DF6C0
			[Token(Token = "0x60027B5")]
			[Address(RVA = "0xF26AB0", Offset = "0xF25EB0", VA = "0x10F26AB0")]
			public static ColorGradingModel.CurvesSettings MFFHDHLBJLI()
			{
				Keyframe[] array = new Keyframe[8];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 829f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[0];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1547f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[7];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1228f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[8];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1056f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1159f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 1908f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1909f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1747f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027B6 RID: 10166 RVA: 0x000E1744 File Offset: 0x000DF944
			[Token(Token = "0x60027B6")]
			[Address(RVA = "0xF247B0", Offset = "0xF23BB0", VA = "0x10F247B0")]
			public static ColorGradingModel.CurvesSettings JNFJFAHENFO()
			{
				Keyframe[] array = new Keyframe[1];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1698f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[6];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 305f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[8];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1988f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[5];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1706f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1319f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 201f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1918f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1276f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027B7 RID: 10167 RVA: 0x000E19C8 File Offset: 0x000DFBC8
			[Token(Token = "0x60027B7")]
			[Address(RVA = "0xF1AA30", Offset = "0xF19E30", VA = "0x10F1AA30")]
			public static ColorGradingModel.CurvesSettings APPBJPGGPHG()
			{
				Keyframe[] array = new Keyframe[0];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1596f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[0];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 400f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[1];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1184f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[5];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1091f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 468f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 221f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1628f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1216f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027B8 RID: 10168 RVA: 0x000E1C4C File Offset: 0x000DFE4C
			[Token(Token = "0x60027B8")]
			[Address(RVA = "0xF1CD30", Offset = "0xF1C130", VA = "0x10F1CD30")]
			public static ColorGradingModel.CurvesSettings DGDKOHDGJPP()
			{
				Keyframe[] array = new Keyframe[1];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 14f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[3];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 302f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[7];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 901f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[3];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 401f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 919f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 701f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1063f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1017f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027B9 RID: 10169 RVA: 0x000E1ED0 File Offset: 0x000E00D0
			[Token(Token = "0x60027B9")]
			[Address(RVA = "0xF27C30", Offset = "0xF27030", VA = "0x10F27C30")]
			public static ColorGradingModel.CurvesSettings MIMAONODNBC()
			{
				Keyframe[] array = new Keyframe[5];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1963f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[6];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1107f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[1];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1450f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[2];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1054f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1513f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 728f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 816f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 20f;
					colorGradingCurve8.m_Loop = true;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027BA RID: 10170 RVA: 0x000E2154 File Offset: 0x000E0354
			[Token(Token = "0x60027BA")]
			[Address(RVA = "0xF21330", Offset = "0xF20730", VA = "0x10F21330")]
			public static ColorGradingModel.CurvesSettings GACHEPJNNDK()
			{
				Keyframe[] array = new Keyframe[0];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 968f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[4];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1848f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[4];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 973f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[4];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1664f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1644f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 124f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 458f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1649f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027BB RID: 10171 RVA: 0x000E23D8 File Offset: 0x000E05D8
			[Token(Token = "0x60027BB")]
			[Address(RVA = "0xF1F8F0", Offset = "0xF1ECF0", VA = "0x10F1F8F0")]
			public static ColorGradingModel.CurvesSettings ENJKLOMPOOG()
			{
				Keyframe[] array = new Keyframe[1];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 144f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[3];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1627f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[1];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1966f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[7];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1975f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 601f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 1911f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1503f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1900f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027BC RID: 10172 RVA: 0x000E265C File Offset: 0x000E085C
			[Token(Token = "0x60027BC")]
			[Address(RVA = "0xF1A170", Offset = "0xF19570", VA = "0x10F1A170")]
			public static ColorGradingModel.CurvesSettings AIGMCBDJFLN()
			{
				Keyframe[] array = new Keyframe[7];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1560f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[1];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1880f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[8];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1039f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[5];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1219f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1913f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 1904f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1431f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1825f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x060027BD RID: 10173 RVA: 0x000E28E4 File Offset: 0x000E0AE4
			[Token(Token = "0x1700007C")]
			public static ColorGradingModel.CurvesSettings defaultSettings
			{
				[Token(Token = "0x60027BD")]
				[Address(RVA = "0xF2A7F0", Offset = "0xF29BF0", VA = "0x10F2A7F0")]
				get
				{
					Keyframe[] array = new Keyframe[2];
					int num = 0;
					array[0] = num;
					int num2 = 0;
					array[6] = array;
					int num3 = num2;
					if (array.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array[7] = num3;
					array[13] = array;
					AnimationCurve curve = new AnimationCurve(array);
					ColorGradingCurve colorGradingCurve;
					colorGradingCurve.curve = curve;
					colorGradingCurve.m_ZeroValue = 0f;
					colorGradingCurve.m_Loop = false;
					Keyframe[] array2 = new Keyframe[2];
					int num4 = 0;
					array2[0] = num4;
					int num5 = 0;
					array2[6] = array2;
					int num6 = num5;
					if (array2.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array2[7] = num6;
					array2[13] = array2;
					AnimationCurve curve2 = new AnimationCurve(array2);
					ColorGradingCurve colorGradingCurve2;
					colorGradingCurve2.curve = curve2;
					colorGradingCurve2.m_ZeroValue = 0f;
					colorGradingCurve2.m_Loop = false;
					Keyframe[] array3 = new Keyframe[2];
					int num7 = 0;
					array3[0] = num7;
					int num8 = 0;
					array3[6] = array3;
					int num9 = num8;
					if (array3.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array3[7] = num9;
					array3[13] = array3;
					AnimationCurve curve3 = new AnimationCurve(array3);
					ColorGradingCurve colorGradingCurve3;
					colorGradingCurve3.curve = curve3;
					colorGradingCurve3.m_ZeroValue = 0f;
					colorGradingCurve3.m_Loop = false;
					Keyframe[] array4 = new Keyframe[2];
					int num10 = 0;
					array4[0] = num10;
					int num11 = 0;
					array4[6] = array4;
					int num12 = num11;
					if (array4.Length > 1)
					{
						array4[7] = num12;
						array4[13] = array4;
						AnimationCurve curve4 = new AnimationCurve(array4);
						ColorGradingCurve colorGradingCurve4;
						colorGradingCurve4.curve = curve4;
						colorGradingCurve4.m_ZeroValue = 0f;
						colorGradingCurve4.m_Loop = false;
						AnimationCurve curve5 = new AnimationCurve();
						ColorGradingCurve colorGradingCurve5;
						colorGradingCurve5.curve = curve5;
						colorGradingCurve5.m_ZeroValue = 0.5f;
						colorGradingCurve5.m_Loop = true;
						AnimationCurve curve6 = new AnimationCurve();
						ColorGradingCurve colorGradingCurve6;
						colorGradingCurve6.curve = curve6;
						colorGradingCurve6.m_ZeroValue = 0.5f;
						colorGradingCurve6.m_Loop = true;
						AnimationCurve curve7 = new AnimationCurve();
						ColorGradingCurve colorGradingCurve7;
						colorGradingCurve7.curve = curve7;
						colorGradingCurve7.m_ZeroValue = 0.5f;
						colorGradingCurve7.m_Loop = false;
						AnimationCurve curve8 = new AnimationCurve();
						ColorGradingCurve colorGradingCurve8;
						colorGradingCurve8.curve = curve8;
						colorGradingCurve8.m_ZeroValue = 0.5f;
						colorGradingCurve8.m_Loop = false;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
			}

			// Token: 0x060027BE RID: 10174 RVA: 0x000E2B68 File Offset: 0x000E0D68
			[Token(Token = "0x60027BE")]
			[Address(RVA = "0xF1BBB0", Offset = "0xF1AFB0", VA = "0x10F1BBB0")]
			public static ColorGradingModel.CurvesSettings BMNHJOEENPG()
			{
				Keyframe[] array = new Keyframe[8];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 419f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[7];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1223f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[0];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 934f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[4];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 828f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1464f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 727f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1570f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1622f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027BF RID: 10175 RVA: 0x000E2DEC File Offset: 0x000E0FEC
			[Token(Token = "0x60027BF")]
			[Address(RVA = "0xF1DEB0", Offset = "0xF1D2B0", VA = "0x10F1DEB0")]
			public static ColorGradingModel.CurvesSettings EGLEMPGDMFE()
			{
				Keyframe[] array = new Keyframe[5];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 670f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[0];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 666f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[1];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1061f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[0];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1919f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1403f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 548f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 788f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1261f;
					colorGradingCurve8.m_Loop = true;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027C0 RID: 10176 RVA: 0x000E3070 File Offset: 0x000E1270
			[Token(Token = "0x60027C0")]
			[Address(RVA = "0xF1E770", Offset = "0xF1DB70", VA = "0x10F1E770")]
			public static ColorGradingModel.CurvesSettings EICNNCEIEED()
			{
				Keyframe[] array = new Keyframe[7];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1390f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[5];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 429f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[0];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 299f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[7];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 148f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1092f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 1693f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1194f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1405f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027C1 RID: 10177 RVA: 0x000E32F4 File Offset: 0x000E14F4
			[Token(Token = "0x60027C1")]
			[Address(RVA = "0xF25070", Offset = "0xF24470", VA = "0x10F25070")]
			public static ColorGradingModel.CurvesSettings LMIDFDODAHN()
			{
				Keyframe[] array = new Keyframe[2];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 448f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[4];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1886f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[1];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 253f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[6];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1388f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1828f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 1944f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 26f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 835f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027C2 RID: 10178 RVA: 0x000E357C File Offset: 0x000E177C
			[Token(Token = "0x60027C2")]
			[Address(RVA = "0xF1F030", Offset = "0xF1E430", VA = "0x10F1F030")]
			public static ColorGradingModel.CurvesSettings EJJGFECOPID()
			{
				Keyframe[] array = new Keyframe[0];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1159f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[2];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1367f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[4];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 893f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[6];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1294f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1762f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 660f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 1509f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 436f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027C3 RID: 10179 RVA: 0x000E3800 File Offset: 0x000E1A00
			[Token(Token = "0x60027C3")]
			[Address(RVA = "0xF284F0", Offset = "0xF278F0", VA = "0x10F284F0")]
			public static ColorGradingModel.CurvesSettings NBIGBEMKAJB()
			{
				Keyframe[] array = new Keyframe[6];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1542f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[3];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 465f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[6];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1725f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[6];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 299f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1889f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 889f;
					colorGradingCurve6.m_Loop = false;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 496f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1311f;
					colorGradingCurve8.m_Loop = true;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027C4 RID: 10180 RVA: 0x000E3A84 File Offset: 0x000E1C84
			[Token(Token = "0x60027C4")]
			[Address(RVA = "0xF23EF0", Offset = "0xF232F0", VA = "0x10F23EF0")]
			public static ColorGradingModel.CurvesSettings IKGHGHKDDCB()
			{
				Keyframe[] array = new Keyframe[7];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 363f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[8];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 975f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[6];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 552f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[4];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1542f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 199f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 563f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 122f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1973f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027C5 RID: 10181 RVA: 0x000E3D08 File Offset: 0x000E1F08
			[Token(Token = "0x60027C5")]
			[Address(RVA = "0xF27370", Offset = "0xF26770", VA = "0x10F27370")]
			public static ColorGradingModel.CurvesSettings MIEJMAGKHCA()
			{
				Keyframe[] array = new Keyframe[6];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 479f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[2];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 818f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[5];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 657f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[5];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1273f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 1046f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 500f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 245f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1072f;
					colorGradingCurve8.m_Loop = true;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027C6 RID: 10182 RVA: 0x000E3F8C File Offset: 0x000E218C
			[Token(Token = "0x60027C6")]
			[Address(RVA = "0xF22D70", Offset = "0xF22170", VA = "0x10F22D70")]
			public static ColorGradingModel.CurvesSettings HMBAKCBOLGK()
			{
				Keyframe[] array = new Keyframe[6];
				int num = 0;
				array[7] = num;
				int num2 = 0;
				array[13] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 1313f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[6];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 323f;
				colorGradingCurve2.m_Loop = false;
				Keyframe[] array3 = new Keyframe[6];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 25f;
				colorGradingCurve3.m_Loop = true;
				Keyframe[] array4 = new Keyframe[3];
				int num10 = 0;
				array4[7] = num10;
				int num11 = 0;
				array4[13] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1396f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 928f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 362f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 473f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 607f;
					colorGradingCurve8.m_Loop = true;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027C7 RID: 10183 RVA: 0x000E4210 File Offset: 0x000E2410
			[Token(Token = "0x60027C7")]
			[Address(RVA = "0xF201B0", Offset = "0xF1F5B0", VA = "0x10F201B0")]
			public static ColorGradingModel.CurvesSettings FALJOKMJNGE()
			{
				Keyframe[] array = new Keyframe[5];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = num3;
				array[13] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 575f;
				colorGradingCurve.m_Loop = false;
				Keyframe[] array2 = new Keyframe[1];
				int num4 = 0;
				array2[0] = num4;
				int num5 = 0;
				array2[6] = array2;
				int num6 = num5;
				if (array2.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array2[7] = num6;
				array2[13] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 1152f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[0];
				int num7 = 0;
				array3[0] = num7;
				int num8 = 0;
				array3[6] = array3;
				int num9 = num8;
				if (array3.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array3[0] = num9;
				array3[6] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 590f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[6];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 0)
				{
					array4[0] = num12;
					array4[6] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 1881f;
					colorGradingCurve4.m_Loop = true;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 265f;
					colorGradingCurve5.m_Loop = true;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 701f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 628f;
					colorGradingCurve7.m_Loop = true;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 103f;
					colorGradingCurve8.m_Loop = true;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x060027C8 RID: 10184 RVA: 0x000E4494 File Offset: 0x000E2694
			[Token(Token = "0x60027C8")]
			[Address(RVA = "0xF21BF0", Offset = "0xF20FF0", VA = "0x10F21BF0")]
			public static ColorGradingModel.CurvesSettings HDLJJNCAGED()
			{
				Keyframe[] array = new Keyframe[4];
				int num = 0;
				array[0] = num;
				int num2 = 0;
				array[6] = array;
				int num3 = num2;
				if (array.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[0] = num3;
				array[6] = array;
				AnimationCurve curve = new AnimationCurve(array);
				ColorGradingCurve colorGradingCurve;
				colorGradingCurve.curve = curve;
				colorGradingCurve.m_ZeroValue = 119f;
				colorGradingCurve.m_Loop = true;
				Keyframe[] array2 = new Keyframe[8];
				int num4 = 0;
				array2[7] = num4;
				int num5 = 0;
				array2[13] = array2;
				int num6 = num5;
				if (array2.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				array2[0] = num6;
				array2[6] = array2;
				AnimationCurve curve2 = new AnimationCurve(array2);
				ColorGradingCurve colorGradingCurve2;
				colorGradingCurve2.curve = curve2;
				colorGradingCurve2.m_ZeroValue = 558f;
				colorGradingCurve2.m_Loop = true;
				Keyframe[] array3 = new Keyframe[8];
				int num7 = 0;
				array3[7] = num7;
				int num8 = 0;
				array3[13] = array3;
				int num9 = num8;
				if (array3.Length <= 1)
				{
					throw new IndexOutOfRangeException();
				}
				array3[7] = num9;
				array3[13] = array3;
				AnimationCurve curve3 = new AnimationCurve(array3);
				ColorGradingCurve colorGradingCurve3;
				colorGradingCurve3.curve = curve3;
				colorGradingCurve3.m_ZeroValue = 1224f;
				colorGradingCurve3.m_Loop = false;
				Keyframe[] array4 = new Keyframe[4];
				int num10 = 0;
				array4[0] = num10;
				int num11 = 0;
				array4[6] = array4;
				int num12 = num11;
				if (array4.Length > 1)
				{
					array4[7] = num12;
					array4[13] = array4;
					AnimationCurve curve4 = new AnimationCurve(array4);
					ColorGradingCurve colorGradingCurve4;
					colorGradingCurve4.curve = curve4;
					colorGradingCurve4.m_ZeroValue = 387f;
					colorGradingCurve4.m_Loop = false;
					AnimationCurve curve5 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve5;
					colorGradingCurve5.curve = curve5;
					colorGradingCurve5.m_ZeroValue = 465f;
					colorGradingCurve5.m_Loop = false;
					AnimationCurve curve6 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve6;
					colorGradingCurve6.curve = curve6;
					colorGradingCurve6.m_ZeroValue = 1904f;
					colorGradingCurve6.m_Loop = true;
					AnimationCurve curve7 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve7;
					colorGradingCurve7.curve = curve7;
					colorGradingCurve7.m_ZeroValue = 542f;
					colorGradingCurve7.m_Loop = false;
					AnimationCurve curve8 = new AnimationCurve();
					ColorGradingCurve colorGradingCurve8;
					colorGradingCurve8.curve = curve8;
					colorGradingCurve8.m_ZeroValue = 1483f;
					colorGradingCurve8.m_Loop = false;
					throw new NullReferenceException();
				}
				throw new IndexOutOfRangeException();
			}

			// Token: 0x0400057C RID: 1404
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400057C")]
			public ColorGradingCurve master;

			// Token: 0x0400057D RID: 1405
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400057D")]
			public ColorGradingCurve red;

			// Token: 0x0400057E RID: 1406
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400057E")]
			public ColorGradingCurve green;

			// Token: 0x0400057F RID: 1407
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400057F")]
			public ColorGradingCurve blue;

			// Token: 0x04000580 RID: 1408
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000580")]
			public ColorGradingCurve hueVShue;

			// Token: 0x04000581 RID: 1409
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000581")]
			public ColorGradingCurve hueVSsat;

			// Token: 0x04000582 RID: 1410
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000582")]
			public ColorGradingCurve satVSsat;

			// Token: 0x04000583 RID: 1411
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000583")]
			public ColorGradingCurve lumVSsat;

			// Token: 0x04000584 RID: 1412
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000584")]
			[HideInInspector]
			public int e_CurrentEditingCurve;

			// Token: 0x04000585 RID: 1413
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000585")]
			[HideInInspector]
			public bool e_CurveY;

			// Token: 0x04000586 RID: 1414
			[FieldOffset(Offset = "0x25")]
			[Token(Token = "0x4000586")]
			[HideInInspector]
			public bool e_CurveR;

			// Token: 0x04000587 RID: 1415
			[FieldOffset(Offset = "0x26")]
			[Token(Token = "0x4000587")]
			[HideInInspector]
			public bool e_CurveG;

			// Token: 0x04000588 RID: 1416
			[FieldOffset(Offset = "0x27")]
			[Token(Token = "0x4000588")]
			[HideInInspector]
			public bool e_CurveB;
		}

		// Token: 0x020000E0 RID: 224
		[Token(Token = "0x20000E0")]
		[Serializable]
		public struct Settings
		{
			// Token: 0x060027C9 RID: 10185 RVA: 0x000E4718 File Offset: 0x000E2918
			[Token(Token = "0x60027C9")]
			[Address(RVA = "0xF304E0", Offset = "0xF2F8E0", VA = "0x10F304E0")]
			public static ColorGradingModel.Settings PJKCNPLBKNH()
			{
				/*
An exception occurred when decompiling this method (060027C9)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::PJKCNPLBKNH()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::NBIGBEMKAJB))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::CGFCPLLPNHM)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::FOAJJELMNJD))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027CA RID: 10186 RVA: 0x000E4774 File Offset: 0x000E2974
			[Token(Token = "0x60027CA")]
			[Address(RVA = "0xF2E2E0", Offset = "0xF2D6E0", VA = "0x10F2E2E0")]
			public static ColorGradingModel.Settings HLJPFCIEEGH()
			{
				/*
An exception occurred when decompiling this method (060027CA)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::HLJPFCIEEGH()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::BIOHLECJHEJ))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::NBIGBEMKAJB)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, callgetter:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::get_defaultSettings))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027CB RID: 10187 RVA: 0x000E47D0 File Offset: 0x000E29D0
			[Token(Token = "0x60027CB")]
			[Address(RVA = "0xF2F1C0", Offset = "0xF2E5C0", VA = "0x10F2F1C0")]
			public static ColorGradingModel.Settings LMIDFDODAHN()
			{
				/*
An exception occurred when decompiling this method (060027CB)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::LMIDFDODAHN()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::DGDKOHDGJPP))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::BMNHJOEENPG)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::EICNNCEIEED))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027CC RID: 10188 RVA: 0x000E482C File Offset: 0x000E2A2C
			[Token(Token = "0x60027CC")]
			[Address(RVA = "0xF2EE40", Offset = "0xF2E240", VA = "0x10F2EE40")]
			public static ColorGradingModel.Settings JNFJFAHENFO()
			{
				/*
An exception occurred when decompiling this method (060027CC)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::JNFJFAHENFO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::LMIDFDODAHN))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::DGDKOHDGJPP)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::MIMAONODNBC)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::IKGHGHKDDCB))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027CD RID: 10189 RVA: 0x000E4864 File Offset: 0x000E2A64
			[Token(Token = "0x60027CD")]
			[Address(RVA = "0xF2CD00", Offset = "0xF2C100", VA = "0x10F2CD00")]
			public static ColorGradingModel.Settings BNKBNDHLFMM()
			{
				/*
An exception occurred when decompiling this method (060027CD)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::BNKBNDHLFMM()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::LCLLPJPMKJI))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::LPLAHDAIBJO)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::FALJOKMJNGE))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027CE RID: 10190 RVA: 0x000E48C0 File Offset: 0x000E2AC0
			[Token(Token = "0x60027CE")]
			[Address(RVA = "0xF2C7B0", Offset = "0xF2BBB0", VA = "0x10F2C7B0")]
			public static ColorGradingModel.Settings BACFKIEJKGO()
			{
				/*
An exception occurred when decompiling this method (060027CE)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::BACFKIEJKGO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::MBJKJABMACA))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::MBJKJABMACA)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::HDLJJNCAGED))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027CF RID: 10191 RVA: 0x000E48F8 File Offset: 0x000E2AF8
			[Token(Token = "0x60027CF")]
			[Address(RVA = "0xF2CB70", Offset = "0xF2BF70", VA = "0x10F2CB70")]
			public static ColorGradingModel.Settings BMNHJOEENPG()
			{
				/*
An exception occurred when decompiling this method (060027CF)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::BMNHJOEENPG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::BMNHJOEENPG))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::AAACLKMBDON)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::EGLEMPGDMFE))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027D0 RID: 10192 RVA: 0x000E4930 File Offset: 0x000E2B30
			[Token(Token = "0x60027D0")]
			[Address(RVA = "0xF2F450", Offset = "0xF2E850", VA = "0x10F2F450")]
			public static ColorGradingModel.Settings LPLAHDAIBJO()
			{
				/*
An exception occurred when decompiling this method (060027D0)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::LPLAHDAIBJO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::MIEJMAGKHCA))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::AAACLKMBDON)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::HLJPFCIEEGH))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027D1 RID: 10193 RVA: 0x000E498C File Offset: 0x000E2B8C
			[Token(Token = "0x60027D1")]
			[Address(RVA = "0xF2FE40", Offset = "0xF2F240", VA = "0x10F2FE40")]
			public static ColorGradingModel.Settings NBIGBEMKAJB()
			{
				/*
An exception occurred when decompiling this method (060027D1)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::NBIGBEMKAJB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::NBIGBEMKAJB))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::IHJEINEPHAC)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::AAACLKMBDON))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027D2 RID: 10194 RVA: 0x000E49E8 File Offset: 0x000E2BE8
			[Token(Token = "0x60027D2")]
			[Address(RVA = "0xF2E850", Offset = "0xF2DC50", VA = "0x10F2E850")]
			public static ColorGradingModel.Settings IHJEINEPHAC()
			{
				/*
An exception occurred when decompiling this method (060027D2)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::IHJEINEPHAC()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::EDDCBBDHAPP))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::DGDKOHDGJPP)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::AAACLKMBDON))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027D3 RID: 10195 RVA: 0x000E4A20 File Offset: 0x000E2C20
			[Token(Token = "0x60027D3")]
			[Address(RVA = "0xF2CF00", Offset = "0xF2C300", VA = "0x10F2CF00")]
			public static ColorGradingModel.Settings CGFCPLLPNHM()
			{
				/*
An exception occurred when decompiling this method (060027D3)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::CGFCPLLPNHM()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::HLJPFCIEEGH))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::MBJKJABMACA)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::NBIGBEMKAJB))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027D4 RID: 10196 RVA: 0x000E4A58 File Offset: 0x000E2C58
			[Token(Token = "0x60027D4")]
			[Address(RVA = "0xF2D6D0", Offset = "0xF2CAD0", VA = "0x10F2D6D0")]
			public static ColorGradingModel.Settings EGLEMPGDMFE()
			{
				/*
An exception occurred when decompiling this method (060027D4)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::EGLEMPGDMFE()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::BACFKIEJKGO))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::MFFHDHLBJLI)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::APPBJPGGPHG))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027D5 RID: 10197 RVA: 0x000E4A90 File Offset: 0x000E2C90
			[Token(Token = "0x60027D5")]
			[Address(RVA = "0xF30070", Offset = "0xF2F470", VA = "0x10F30070")]
			public static ColorGradingModel.Settings NGGEMNNCKMM()
			{
				/*
An exception occurred when decompiling this method (060027D5)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::NGGEMNNCKMM()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::IHMAAMAJJEB))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::LPLAHDAIBJO)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::DGDKOHDGJPP))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027D6 RID: 10198 RVA: 0x000E4AC8 File Offset: 0x000E2CC8
			[Token(Token = "0x60027D6")]
			[Address(RVA = "0xF302B0", Offset = "0xF2F6B0", VA = "0x10F302B0")]
			public static ColorGradingModel.Settings NKNFIFFGGPI()
			{
				/*
An exception occurred when decompiling this method (060027D6)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::NKNFIFFGGPI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::FOAJJELMNJD))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::CGFCPLLPNHM)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::IKGHGHKDDCB))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027D7 RID: 10199 RVA: 0x000E4B24 File Offset: 0x000E2D24
			[Token(Token = "0x60027D7")]
			[Address(RVA = "0xF2C2C0", Offset = "0xF2B6C0", VA = "0x10F2C2C0")]
			public static ColorGradingModel.Settings AAACLKMBDON()
			{
				/*
An exception occurred when decompiling this method (060027D7)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::AAACLKMBDON()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::EICNNCEIEED))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::AAACLKMBDON)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::MIEJMAGKHCA))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027D8 RID: 10200 RVA: 0x000E4B5C File Offset: 0x000E2D5C
			[Token(Token = "0x60027D8")]
			[Address(RVA = "0xF2DE10", Offset = "0xF2D210", VA = "0x10F2DE10")]
			public static ColorGradingModel.Settings FOAJJELMNJD()
			{
				/*
An exception occurred when decompiling this method (060027D8)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::FOAJJELMNJD()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::DGDKOHDGJPP))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::HDLJJNCAGED)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::MIMAONODNBC)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::LPLAHDAIBJO))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027D9 RID: 10201 RVA: 0x000E4B94 File Offset: 0x000E2D94
			[Token(Token = "0x60027D9")]
			[Address(RVA = "0xF2C8F0", Offset = "0xF2BCF0", VA = "0x10F2C8F0")]
			public static ColorGradingModel.Settings BIOHLECJHEJ()
			{
				/*
An exception occurred when decompiling this method (060027D9)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::BIOHLECJHEJ()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::FALJOKMJNGE))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::HDLJJNCAGED)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::LPLAHDAIBJO))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027DA RID: 10202 RVA: 0x000E4BF0 File Offset: 0x000E2DF0
			[Token(Token = "0x60027DA")]
			[Address(RVA = "0xF2D4D0", Offset = "0xF2C8D0", VA = "0x10F2D4D0")]
			public static ColorGradingModel.Settings EDDCBBDHAPP()
			{
				/*
An exception occurred when decompiling this method (060027DA)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::EDDCBBDHAPP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::ENJKLOMPOOG))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::MBJKJABMACA)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::MFFHDHLBJLI))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027DB RID: 10203 RVA: 0x000E4C28 File Offset: 0x000E2E28
			[Token(Token = "0x60027DB")]
			[Address(RVA = "0xF2EB60", Offset = "0xF2DF60", VA = "0x10F2EB60")]
			public static ColorGradingModel.Settings IKGHGHKDDCB()
			{
				/*
An exception occurred when decompiling this method (060027DB)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::IKGHGHKDDCB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::BNKBNDHLFMM))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, callgetter:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::get_defaultSettings)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::FALJOKMJNGE))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027DC RID: 10204 RVA: 0x000E4C84 File Offset: 0x000E2E84
			[Token(Token = "0x60027DC")]
			[Address(RVA = "0xF2DB80", Offset = "0xF2CF80", VA = "0x10F2DB80")]
			public static ColorGradingModel.Settings ENJKLOMPOOG()
			{
				/*
An exception occurred when decompiling this method (060027DC)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::ENJKLOMPOOG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::EGLEMPGDMFE))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::DGDKOHDGJPP)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::MIEJMAGKHCA))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027DD RID: 10205 RVA: 0x000E4CBC File Offset: 0x000E2EBC
			[Token(Token = "0x60027DD")]
			[Address(RVA = "0xF2D9F0", Offset = "0xF2CDF0", VA = "0x10F2D9F0")]
			public static ColorGradingModel.Settings EJJGFECOPID()
			{
				/*
An exception occurred when decompiling this method (060027DD)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::EJJGFECOPID()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::BACFKIEJKGO))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::AAACLKMBDON)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::EJJGFECOPID))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027DE RID: 10206 RVA: 0x000E4CF4 File Offset: 0x000E2EF4
			[Token(Token = "0x60027DE")]
			[Address(RVA = "0xF2F0E0", Offset = "0xF2E4E0", VA = "0x10F2F0E0")]
			public static ColorGradingModel.Settings LCLLPJPMKJI()
			{
				/*
An exception occurred when decompiling this method (060027DE)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::LCLLPJPMKJI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::IKGHGHKDDCB))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::IHJEINEPHAC)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::CGFCPLLPNHM))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x060027DF RID: 10207 RVA: 0x000E4D2C File Offset: 0x000E2F2C
			[Token(Token = "0x1700007D")]
			public static ColorGradingModel.Settings defaultSettings
			{
				[Token(Token = "0x60027DF")]
				[Address(RVA = "0xF30820", Offset = "0xF2FC20", VA = "0x10F30820")]
				get
				{
					/*
An exception occurred when decompiling this method (060027DF)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::get_defaultSettings()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, callgetter:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::get_defaultSettings))); 	stloc:float32(var_2_1C, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, callgetter:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::get_defaultSettings)))); 	stloc:Rect(var_3_22, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_28, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_2F, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_36, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_3D, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_8_44, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_9_50, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, callgetter:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::get_defaultSettings))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
				}
			}

			// Token: 0x060027E0 RID: 10208 RVA: 0x000E4D8C File Offset: 0x000E2F8C
			[Token(Token = "0x60027E0")]
			[Address(RVA = "0xF2F6F0", Offset = "0xF2EAF0", VA = "0x10F2F6F0")]
			public static ColorGradingModel.Settings MBJKJABMACA()
			{
				/*
An exception occurred when decompiling this method (060027E0)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::MBJKJABMACA()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::BIOHLECJHEJ))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::NBIGBEMKAJB)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::MIMAONODNBC)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::FALJOKMJNGE))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027E1 RID: 10209 RVA: 0x000E4DC4 File Offset: 0x000E2FC4
			[Token(Token = "0x60027E1")]
			[Address(RVA = "0xF2FC30", Offset = "0xF2F030", VA = "0x10F2FC30")]
			public static ColorGradingModel.Settings MIMAONODNBC()
			{
				/*
An exception occurred when decompiling this method (060027E1)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::MIMAONODNBC()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::FOAJJELMNJD))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::HDLJJNCAGED)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::MIMAONODNBC)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::EICNNCEIEED))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027E2 RID: 10210 RVA: 0x000E4DFC File Offset: 0x000E2FFC
			[Token(Token = "0x60027E2")]
			[Address(RVA = "0xF2E1E0", Offset = "0xF2D5E0", VA = "0x10F2E1E0")]
			public static ColorGradingModel.Settings HDLJJNCAGED()
			{
				/*
An exception occurred when decompiling this method (060027E2)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::HDLJJNCAGED()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::LMIDFDODAHN))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::MBJKJABMACA)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::MIMAONODNBC)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::BMNHJOEENPG))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027E3 RID: 10211 RVA: 0x000E4E34 File Offset: 0x000E3034
			[Token(Token = "0x60027E3")]
			[Address(RVA = "0xF2E5B0", Offset = "0xF2D9B0", VA = "0x10F2E5B0")]
			public static ColorGradingModel.Settings HMBAKCBOLGK()
			{
				/*
An exception occurred when decompiling this method (060027E3)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::HMBAKCBOLGK()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::DGDKOHDGJPP))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, callgetter:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::get_defaultSettings)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::EJJGFECOPID))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027E4 RID: 10212 RVA: 0x000E4E90 File Offset: 0x000E3090
			[Token(Token = "0x60027E4")]
			[Address(RVA = "0xF2D810", Offset = "0xF2CC10", VA = "0x10F2D810")]
			public static ColorGradingModel.Settings EICNNCEIEED()
			{
				/*
An exception occurred when decompiling this method (060027E4)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::EICNNCEIEED()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::CGFCPLLPNHM))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::HDLJJNCAGED)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::APPBJPGGPHG))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027E5 RID: 10213 RVA: 0x000E4EC8 File Offset: 0x000E30C8
			[Token(Token = "0x60027E5")]
			[Address(RVA = "0xF2C630", Offset = "0xF2BA30", VA = "0x10F2C630")]
			public static ColorGradingModel.Settings APPBJPGGPHG()
			{
				/*
An exception occurred when decompiling this method (060027E5)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::APPBJPGGPHG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::LPLAHDAIBJO))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::DGDKOHDGJPP)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::MIMAONODNBC)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::JNFJFAHENFO))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027E6 RID: 10214 RVA: 0x000E4F00 File Offset: 0x000E3100
			[Token(Token = "0x60027E6")]
			[Address(RVA = "0xF2D1C0", Offset = "0xF2C5C0", VA = "0x10F2D1C0")]
			public static ColorGradingModel.Settings DGDKOHDGJPP()
			{
				/*
An exception occurred when decompiling this method (060027E6)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::DGDKOHDGJPP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::BIOHLECJHEJ))); 	stloc:Rect(var_14_1E, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_15_25, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_16_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_17_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_18_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_19_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_20_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::HDLJJNCAGED))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027E7 RID: 10215 RVA: 0x000E4F5C File Offset: 0x000E315C
			[Token(Token = "0x60027E7")]
			[Address(RVA = "0xF2F7D0", Offset = "0xF2EBD0", VA = "0x10F2F7D0")]
			public static ColorGradingModel.Settings MFFHDHLBJLI()
			{
				/*
An exception occurred when decompiling this method (060027E7)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::MFFHDHLBJLI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::BIOHLECJHEJ))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::BMNHJOEENPG)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::MIEJMAGKHCA))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027E8 RID: 10216 RVA: 0x000E4F94 File Offset: 0x000E3194
			[Token(Token = "0x60027E8")]
			[Address(RVA = "0xF2DFF0", Offset = "0xF2D3F0", VA = "0x10F2DFF0")]
			public static ColorGradingModel.Settings GACHEPJNNDK()
			{
				/*
An exception occurred when decompiling this method (060027E8)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::GACHEPJNNDK()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::FALJOKMJNGE))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::HDLJJNCAGED)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::MIMAONODNBC))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027E9 RID: 10217 RVA: 0x000E4FCC File Offset: 0x000E31CC
			[Token(Token = "0x60027E9")]
			[Address(RVA = "0xF2DC60", Offset = "0xF2D060", VA = "0x10F2DC60")]
			public static ColorGradingModel.Settings FALJOKMJNGE()
			{
				/*
An exception occurred when decompiling this method (060027E9)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::FALJOKMJNGE()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::LMIDFDODAHN))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::MBJKJABMACA)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::FALJOKMJNGE))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027EA RID: 10218 RVA: 0x000E5004 File Offset: 0x000E3204
			[Token(Token = "0x60027EA")]
			[Address(RVA = "0xF2E990", Offset = "0xF2DD90", VA = "0x10F2E990")]
			public static ColorGradingModel.Settings IHMAAMAJJEB()
			{
				/*
An exception occurred when decompiling this method (060027EA)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::IHMAAMAJJEB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::BACFKIEJKGO))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::MFFHDHLBJLI)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::IKGHGHKDDCB))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027EB RID: 10219 RVA: 0x000E5060 File Offset: 0x000E3260
			[Token(Token = "0x60027EB")]
			[Address(RVA = "0xF30660", Offset = "0xF2FA60", VA = "0x10F30660")]
			public static ColorGradingModel.Settings PMOLHGDDEPI()
			{
				/*
An exception occurred when decompiling this method (060027EB)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::PMOLHGDDEPI()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::EICNNCEIEED))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, callgetter:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::get_defaultSettings)))); 	stloc:ColorWheelsSettings(var_2_20, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_3_2B, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::EGLEMPGDMFE))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027EC RID: 10220 RVA: 0x000E5098 File Offset: 0x000E3298
			[Token(Token = "0x60027EC")]
			[Address(RVA = "0xF2C400", Offset = "0xF2B800", VA = "0x10F2C400")]
			public static ColorGradingModel.Settings AIGMCBDJFLN()
			{
				/*
An exception occurred when decompiling this method (060027EC)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::AIGMCBDJFLN()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, callgetter:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::get_defaultSettings))); 	stloc:float32(var_1_1A, ldfld:float32(Vector3::y, ldfld:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](ChannelMixerSettings::green, call:ChannelMixerSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/ChannelMixerSettings&](ChannelMixerSettings::IHJEINEPHAC)))); 	stloc:Rect(var_2_20, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_3_26, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_4_2C, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_5_33, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_6_3A, callgetter:Rect(Rect::get_zero)); 	stloc:Rect(var_7_41, callgetter:Rect(Rect::get_zero)); 	stloc:ColorGradingCurve(var_8_4D, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::HDLJJNCAGED))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x060027ED RID: 10221 RVA: 0x000E50F4 File Offset: 0x000E32F4
			[Token(Token = "0x60027ED")]
			[Address(RVA = "0xF2FA30", Offset = "0xF2EE30", VA = "0x10F2FA30")]
			public static ColorGradingModel.Settings MIEJMAGKHCA()
			{
				/*
An exception occurred when decompiling this method (060027ED)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.PostProcessing.ColorGradingModel/Settings UnityEngine.PostProcessing.ColorGradingModel/Settings::MIEJMAGKHCA()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_0_0A, ldfld:float32(TonemappingSettings::neutralWhiteClip, call:TonemappingSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/TonemappingSettings&](TonemappingSettings::MBJKJABMACA))); 	stloc:ColorWheelsSettings(var_12_16, call:ColorWheelsSettings(ColorWheelsSettings::HLJPFCIEEGH)); 	stloc:ColorGradingCurve(var_13_22, ldfld:ColorGradingCurve(CurvesSettings::hueVShue, call:CurvesSettings[exp:valuetype UnityEngine.PostProcessing.ColorGradingModel/CurvesSettings&](CurvesSettings::MIMAONODNBC))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
			}

			// Token: 0x04000589 RID: 1417
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000589")]
			public ColorGradingModel.TonemappingSettings tonemapping;

			// Token: 0x0400058A RID: 1418
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400058A")]
			public ColorGradingModel.BasicSettings basic;

			// Token: 0x0400058B RID: 1419
			[FieldOffset(Offset = "0x34")]
			[Token(Token = "0x400058B")]
			public ColorGradingModel.ChannelMixerSettings channelMixer;

			// Token: 0x0400058C RID: 1420
			[FieldOffset(Offset = "0x5C")]
			[Token(Token = "0x400058C")]
			public ColorGradingModel.ColorWheelsSettings colorWheels;

			// Token: 0x0400058D RID: 1421
			[FieldOffset(Offset = "0xC0")]
			[Token(Token = "0x400058D")]
			public ColorGradingModel.CurvesSettings curves;
		}
	}
}
