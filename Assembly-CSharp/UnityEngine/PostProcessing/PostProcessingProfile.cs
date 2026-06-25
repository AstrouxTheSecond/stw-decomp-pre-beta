using System;
using Cpp2IlInjected;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000102 RID: 258
	[Token(Token = "0x2000102")]
	public class PostProcessingProfile : ScriptableObject
	{
		// Token: 0x06002BB7 RID: 11191 RVA: 0x000EDD50 File Offset: 0x000EBF50
		[Token(Token = "0x6002BB7")]
		[Address(RVA = "0xBF2940", Offset = "0xBF1D40", VA = "0x10BF2940")]
		public PostProcessingProfile()
		{
			BuiltinDebugViewsModel builtinDebugViewsModel = new BuiltinDebugViewsModel();
			this.debugViews = builtinDebugViewsModel;
			this.fog = new FogModel
			{
				m_Settings = (ulong)1L
			};
			AntialiasingModel antialiasingModel = new AntialiasingModel();
			this.antialiasing = antialiasingModel;
			AmbientOcclusionModel ambientOcclusionModel = new AmbientOcclusionModel();
			this.ambientOcclusion = ambientOcclusionModel;
			ScreenSpaceReflectionModel.Settings defaultSettings = ScreenSpaceReflectionModel.Settings.defaultSettings;
			ScreenSpaceReflectionModel.IntensitySettings intensity = defaultSettings.intensity;
			ScreenSpaceReflectionModel.ScreenEdgeMask screenEdgeMask = defaultSettings.screenEdgeMask;
			ScreenSpaceReflectionModel screenSpaceReflectionModel;
			screenSpaceReflectionModel.m_Settings.intensity = intensity;
			screenSpaceReflectionModel.m_Settings.screenEdgeMask = screenEdgeMask;
			this.screenSpaceReflection = screenSpaceReflectionModel;
			DepthOfFieldModel depthOfFieldModel = new DepthOfFieldModel();
			int num = 0;
			depthOfFieldModel.m_Settings.kernelSize = (DepthOfFieldModel.FHONDOJPALC)((ulong)1L);
			this.depthOfField = depthOfFieldModel;
			MotionBlurModel motionBlurModel = new MotionBlurModel();
			int frameBlending = num;
			motionBlurModel.m_Settings.frameBlending = (float)frameBlending;
			this.motionBlur = motionBlurModel;
			this.eyeAdaptation = new EyeAdaptationModel
			{
				m_Settings = 
				{
					logMax = (int)((ulong)4L)
				}
			};
			BloomModel bloomModel = new BloomModel();
			this.bloom = bloomModel;
			ColorGradingModel colorGradingModel = new ColorGradingModel();
			this.colorGrading = colorGradingModel;
			UserLutModel userLutModel = new UserLutModel();
			this.userLut = userLutModel;
			ChromaticAberrationModel chromaticAberrationModel = new ChromaticAberrationModel();
			this.chromaticAberration = chromaticAberrationModel;
			GrainModel grainModel = new GrainModel();
			int settings = 0;
			grainModel.m_Settings = settings;
			this.grain = grainModel;
			VignetteModel vignetteModel = new VignetteModel();
			this.vignette = vignetteModel;
			this.dithering = new DitheringModel
			{
				m_Settings = (ulong)0L
			};
		}

		// Token: 0x04000600 RID: 1536
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000600")]
		public BuiltinDebugViewsModel debugViews;

		// Token: 0x04000601 RID: 1537
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000601")]
		public FogModel fog;

		// Token: 0x04000602 RID: 1538
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000602")]
		public AntialiasingModel antialiasing;

		// Token: 0x04000603 RID: 1539
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000603")]
		public AmbientOcclusionModel ambientOcclusion;

		// Token: 0x04000604 RID: 1540
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000604")]
		public ScreenSpaceReflectionModel screenSpaceReflection;

		// Token: 0x04000605 RID: 1541
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000605")]
		public DepthOfFieldModel depthOfField;

		// Token: 0x04000606 RID: 1542
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000606")]
		public MotionBlurModel motionBlur;

		// Token: 0x04000607 RID: 1543
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000607")]
		public EyeAdaptationModel eyeAdaptation;

		// Token: 0x04000608 RID: 1544
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000608")]
		public BloomModel bloom;

		// Token: 0x04000609 RID: 1545
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000609")]
		public ColorGradingModel colorGrading;

		// Token: 0x0400060A RID: 1546
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400060A")]
		public UserLutModel userLut;

		// Token: 0x0400060B RID: 1547
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400060B")]
		public ChromaticAberrationModel chromaticAberration;

		// Token: 0x0400060C RID: 1548
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400060C")]
		public GrainModel grain;

		// Token: 0x0400060D RID: 1549
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400060D")]
		public VignetteModel vignette;

		// Token: 0x0400060E RID: 1550
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400060E")]
		public DitheringModel dithering;
	}
}
