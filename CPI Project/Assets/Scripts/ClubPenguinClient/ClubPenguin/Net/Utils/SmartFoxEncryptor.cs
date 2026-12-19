using ClubPenguin.Net.Client;
using Sfs3.Client.Entities.Data;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Net.Utils
{
	[NoAutoStaticsCleanup]
	public class SmartFoxEncryptor
	{
		private const int InitializationVectorSize = 16;

		private static readonly string ENCRYPTED_PARAMETER = "ep";

		private static readonly RandomNumberGenerator rng = new RNGCryptoServiceProvider();

		private readonly AesManaged symmetricAlgorithm;

		public SmartFoxEncryptor(byte[] key)
		{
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

		public void EncryptParameter(string parameterKey, Dictionary<string, SFSDataWrapper> parameters)
		{
			if (!parameters.ContainsKey(parameterKey))
			{
				throw new Exception("Failed to encrypt parameter '" + parameterKey + "'. Parameter not found.");
			}
			SFSDataWrapper sFSDataWrapper = parameters[parameterKey];
			if (sFSDataWrapper.Type != (int)SFSDataType.STRING)
			{
				throw new Exception("Failed to encrypt parameter '" + parameterKey + "'. Parameter is not a string.");
			}
			string s = sFSDataWrapper.Data.ToString();
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			byte[] inArray = Encrypt(bytes);
			string str = Convert.ToBase64String(inArray);
			parameters[parameterKey] = SmartFoxGameServerClientShared.serialize(str);
			parameters.Add(ENCRYPTED_PARAMETER, SmartFoxGameServerClientShared.serialize(parameterKey));
		}

		public void DecryptParameters(ISFSObject parameters)
		{
			if (parameters.ContainsKey(ENCRYPTED_PARAMETER))
			{
				string utfString = parameters.GetString(ENCRYPTED_PARAMETER);
				string utfString2 = parameters.GetString(utfString);
				byte[] bytes = Convert.FromBase64String(utfString2);
				byte[] bytes2 = Decrypt(bytes);
				string @string = Encoding.UTF8.GetString(bytes2);
				parameters.PutString(utfString, @string);
			}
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
