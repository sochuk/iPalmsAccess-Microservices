using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace iPalmsAccess.Shared.Utilities
{
    public sealed class DataImage
    {
        private static readonly Regex DataUriPattern = new Regex(@"^data\:(?<mimeType>image\/(?<imageType>png|tiff|jpg|gif));base64,(?<data>[A-Z0-9\+\/\=]+)$", RegexOptions.Compiled | RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase);

        private DataImage(string mimeType, string imageType, byte[] rawData)
        {
            MimeType = mimeType;
            RawData = rawData;
            ImageType = imageType;
        }

        public string MimeType { get; }
        public byte[] RawData { get; }
        public string ImageType { get; }

        public Image<Rgba32> Picture
        {
            get
            {
                return Image.Load<Rgba32>(RawData);
            }
        }



        public static string Parse(string dataUri, out DataImage image)
        {
            image = null;
            if (string.IsNullOrWhiteSpace(dataUri)) return string.Empty;


            //if (!match.Success) return false;
            string base64Data = string.Empty;
            string mimeType = "image";
            string imageType = string.Empty;

            Match match = DataUriPattern.Match(dataUri);
            if (match.Success)
            {
                mimeType = match.Groups["mimeType"].Value;
                imageType = match.Groups["imageType"].Value;
                base64Data = match.Groups["data"].Value;
            }

            if (string.IsNullOrWhiteSpace(base64Data))
                base64Data = dataUri;
            try
            {
                byte[] rawData = Convert.FromBase64String(base64Data);
                image = rawData.Length == 0 ? null : new DataImage(mimeType, imageType, rawData);
                return base64Data;
            }
            catch (FormatException)
            {
                return string.Empty;
            }
        }

        public static string Parse(string dataUri)
        {
            DataImage image = null;
            return Parse(dataUri, out image);
        }

        
    }
}
