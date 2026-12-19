using System;
using System.Security.Cryptography;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Net.Utils
{
	[NoAutoStaticsCleanup]
	public class CPEncryptor
	{
		private const int InitializationVectorSize = 16;

		private static readonly RandomNumberGenerator rng = new RNGCryptoServiceProvider();

		private readonly AesManaged symmetricAlgorithm;

		public string KeyId
		{
			get;
			private set;
		}

		public CPEncryptor(string keyId, byte[] key)
		{
			KeyId = keyId;
			if (key.Length != 32)
			{
				throw new ArgumentException("Invalid key length: " + key.Length + " bytes. Must be 32 bytes long.");
			}
			symmetricAlgorithm = new AesManaged
			{
				Key = key,
				Mode = CipherMode.CBC,
				Padding = PaddingMode.PKCS7
			};
		}

		public byte[] Encrypt(byte[] bytes)
		{
			byte[] initializationVector = new byte[InitializationVectorSize];
			rng.GetBytes(initializationVector);
			byte[] array;
			lock (symmetricAlgorithm)
			{
				using (ICryptoTransform cryptoTransform = symmetricAlgorithm.CreateEncryptor(symmetricAlgorithm.Key, initializationVector))
				{
					array = cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
				}
			}
			byte[] array2 = new byte[InitializationVectorSize + array.Length];
			Array.Copy(initializationVector, 0, array2, 0, InitializationVectorSize);
			Array.Copy(array, 0, array2, InitializationVectorSize, array.Length);
			return array2;
		}

		public byte[] Decrypt(byte[] bytes)
		{
			if (bytes.Length <= 16)
			{
				throw new ArgumentException("Invalid byte array length: " + bytes.Length + ". Must be over 16 bytes long.");
			}
			byte[] initializationVector = new byte[InitializationVectorSize];
			Array.Copy(bytes, 0, initializationVector, 0, InitializationVectorSize);
			lock (symmetricAlgorithm)
			{
				using (ICryptoTransform cryptoTransform = symmetricAlgorithm.CreateDecryptor(symmetricAlgorithm.Key, initializationVector))
				{
					return cryptoTransform.TransformFinalBlock(bytes, InitializationVectorSize, bytes.Length - InitializationVectorSize);
				}
			}
		}
	}
}
