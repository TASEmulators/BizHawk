using System.Diagnostics;
using System.IO;

using BizHawk.Emulation.Common;
using BizHawk.Emulation.Cores.Nintendo.N64.NativeApi;

namespace BizHawk.Emulation.Cores.Nintendo.N64
{
	public partial class N64 : IStatable
	{
		public bool AvoidRewind => false;

		public void SaveStateBinary(BinaryWriter writer)
		{
			byte[] data = SaveStatePrivateBuff;
			int bytes_used = api.SaveState(data);

			writer.Write(bytes_used);
			writer.Write(data, 0, bytes_used);

			byte[] saveram = api.SaveSaveram();
			writer.Write(saveram);
			if (saveram.Length != mupen64plusApi.kSaveramSize)
			{
				throw new InvalidOperationException("Unexpected N64 SaveRam size");
			}

			// other variables
			writer.Write(IsLagFrame);
			writer.Write(LagCount);
			writer.Write(Frame);
		}

		public void LoadStateBinary(BinaryReader reader)
		{
			int length = reader.ReadInt32();
			if (length < 16788288)
			{
				throw new SavestateSizeMismatchException("Wrong N64 savestate size");
			}

			var data = new byte[length];
			var numRead = reader.Read(data, 0, length);
			Debug.Assert(numRead == length, "should read exactly as many bytes as requested (state)");
			api.LoadState(data);

			numRead = reader.Read(SaveStatePrivateBuff, 0, mupen64plusApi.kSaveramSize);
			Debug.Assert(numRead is mupen64plusApi.kSaveramSize, "should read exactly as many bytes as requested (saveram)");
			api.LoadSaveram(SaveStatePrivateBuff);

			// other variables
			IsLagFrame = reader.ReadBoolean();
			LagCount = reader.ReadInt32();
			Frame = reader.ReadInt32();
		}

		private readonly byte[] SaveStatePrivateBuff = new byte[16788288 + 1024];
	}
}
