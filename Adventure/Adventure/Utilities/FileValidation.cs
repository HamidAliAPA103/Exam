using Adventure.Utilities.size;
using Microsoft.AspNetCore.Mvc;

namespace Adventure.Utilities
{
    public static  class FileValidation
    {
        public static bool CheckFileType(this IFormFile file, string typy)
        {
            if (file.ContentType.Contains(typy))
            {
                 return true;
            }
            return false;
        }

        public static bool CheckFileSize(this IFormFile file ,FileSize fileSize ,long size )
        {
            switch (fileSize)
            {
                case FileSize.Kb:
                    return file.Length<= size * 1024;
                case FileSize.Mb:
                    return file.Length<= size * 1024 * 1024;
                case FileSize.Gb:
                    return file.Length<= size * 1024 * 1024 * 1024;

            }
            return false;
        }
        public static async Task<string> CreateFileAsync(this IFormFile file , params string[] roots)
        {
            string filename= string.Concat(Guid.NewGuid().ToString(),file.FileName);

            string path = string.Empty;

            for (int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path , roots[i]);
            }
            path = Path.Combine(path, filename);

            using (FileStream fileStream = new FileStream(path,FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return filename;

        }

        public static void DeleteFile(this string filename,params string[ ] roots)
        {
            string path = string.Empty;

            for (int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path , roots[i]);
            }
            path = Path.Combine(path, filename);

            File.Delete(path);
        }





    }
}
