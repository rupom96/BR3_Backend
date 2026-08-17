using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.IO;

namespace Service.Common_Service
{
	public class DBZEncription
	{
		#region Member
		private byte[] key = { };
		private byte[] IV = { 0x12, 0x34, 0x56, 0x78, 0x90, 0xab, 0xcd, 0xef };
		private string[] GenerateKey ={"HNJLXDBZ" ,"DBZFWEKF" ,"YD9CNDBZ","DBZKN6YR","VNYUCDBZ","DBZXQKUY","ENZBEDBZ","DBZ2YFHP","RFCE3DBZ","DBZS3IQ8","YIJ0EDBZ","DBZNDZEF","4JRNHDBZ","DBZOXZDT","JZALGDBZ","DBZSAKZT","M4Z2KDBZ","DBZFIYII","SPUWADBZ","DBZOSSUC",
					   "LPPEIDBZ" ,"DBZS3M1N","6GO1KDBZ","DBZCMWWZ", "3UCYJDBZ"};
		private DbzEncryptDecryptKey oDbzEncryptDecryptKey = new DbzEncryptDecryptKey();
		#endregion



		public string Decrypt(string stringToDecrypt)
		{

			try
			{
				string sEncryptionKey = GenerateKey[int.Parse(stringToDecrypt.Substring(stringToDecrypt.Length - 2, 2))];

				stringToDecrypt = stringToDecrypt.Remove(stringToDecrypt.Length - 2, 2);
				byte[] inputByteArray = new byte[stringToDecrypt.Length + 1];

				key = Encoding.UTF8.GetBytes(sEncryptionKey);
				DESCryptoServiceProvider des = new();
				inputByteArray = Convert.FromBase64String(stringToDecrypt);
				MemoryStream ms = new MemoryStream();
				CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write);
				cs.Write(inputByteArray, 0, inputByteArray.Length);
				cs.FlushFinalBlock();
				Encoding encoding = Encoding.UTF8;
				return encoding.GetString(ms.ToArray());
			}
			catch (Exception e)
			{
				return e.Message;
			}
		}

		//public string Encrypt(string stringToEncrypt)
		//{
		//    try
		//    {
		//        oDbzEncryptDecryptKey = GetEncryptKey();

		//        key = System.Text.Encoding.UTF8.GetBytes(oDbzEncryptDecryptKey.KeyValue);
		//        DESCryptoServiceProvider des = new ();
		//        byte[] inputByteArray = Encoding.UTF8.GetBytes(stringToEncrypt);
		//        MemoryStream ms = new MemoryStream();
		//        CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(key, IV), CryptoStreamMode.Write);
		//        cs.Write(inputByteArray, 0, inputByteArray.Length);
		//        cs.FlushFinalBlock();
		//        return Convert.ToBase64String(ms.ToArray()) + oDbzEncryptDecryptKey.KeyIndex.ToString("00");
		//    }
		//    catch (Exception e)
		//    {
		//        return e.Message;
		//    }
		//}

		//private DbzEncryptDecryptKey GetEncryptKey()
		//{
		//    DbzEncryptDecryptKey okey = new DbzEncryptDecryptKey();
		//    string EncKey = "";
		//    Random random = new Random();

		//    int i = random.Next(25);

		//    EncKey = GenerateKey[i];

		//    okey.KeyIndex = i;
		//    okey.KeyValue = EncKey;


		//    return okey;
		//}
	}
}
