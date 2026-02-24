using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.Fonts;
using System;
using System.IO;

namespace TNH_Web.Models
{
    public class Utility
    {
        public byte[] CreateCaptcha()
        {
            const int Width = 150;
            const int Height = 40;
            string captchaText = GenerateRandomText(5);

            // *** 1. Save the captcha text to Session for validation ***
            // Access the current HttpContext (required for Session)
            var httpContext = new HttpContextAccessor().HttpContext;
            httpContext.Session.SetString("Captcha", captchaText);


            // 2. Load a font (You might need to adjust this)
            FontCollection collection = new FontCollection();

            // --- RECOMMENDED FIX ---
            // Load system fonts available on the machine/server
            collection.AddSystemFonts();
            FontFamily family = collection.Get("Arial"); // Use a common font name
            // -----------------------

            // Note: If 'Arial' is not found, you may need to manually load a .ttf file
            // Example: FontFamily family = collection.Add("path/to/myfont.ttf"); 
            // Make sure the font file is copied to the output directory.

            Font font = family.CreateFont(24, FontStyle.Bold);


            using (Image<Rgba32> image = new Image<Rgba32>(Width, Height))
            {
                image.Mutate(ctx =>
                {
                    // Set a white background
                    ctx.Fill(Color.White);

                    // Add some noise (random lines)
                    Random rand = new Random();
                    for (int i = 0; i < 5; i++)
                    {
                        var color = Color.Gray;
                        var point1 = new PointF(rand.Next(Width), rand.Next(Height));
                        var point2 = new PointF(rand.Next(Width), rand.Next(Height));
                        ctx.DrawLine(color, 2, point1, point2);
                    }

                    // Draw the Captcha text (The PointF specifies the starting location)
                    ctx.DrawText(captchaText, font, Color.Black, new PointF(10, 5));
                });

                // 3. Convert the image to a byte array (JPEG format)
                using (var ms = new MemoryStream())
                {
                    image.SaveAsJpeg(ms, new JpegEncoder());
                    return ms.ToArray();
                }
            }
        }

        private string GenerateRandomText(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            char[] stringChars = new char[length];

            for (int i = 0; i < length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            return new string(stringChars);
        }
    }
}