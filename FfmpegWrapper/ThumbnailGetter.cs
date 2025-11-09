using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace FfmpegWrapper {
    public class ThumbnailGetter {

        // COM interface and helpers
        [ComImport, Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IShellItemImageFactory {
            void GetImage(SIZE size, SIIGBF flags, out IntPtr phbm);
        }

        [StructLayout(LayoutKind.Sequential)]
        struct SIZE { public int cx; public int cy; }

        [Flags]
        enum SIIGBF : uint {
            RESIZETOFIT = 0,
            BIGGERSIZEOK = 1,
            MEMORYONLY = 2,
            ICONONLY = 4,
            THUMBNAILONLY = 8,
            INCACHEONLY = 0x10
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SHCreateItemFromParsingName([MarshalAs(UnmanagedType.LPWStr)] string pszPath, IntPtr pbc, ref Guid riid, out IntPtr ppv);

        [DllImport("gdi32.dll")]
        static extern bool DeleteObject(IntPtr hObject);

        // Usage: returns PNG bytes for `filePath`
        public static byte[]? GetShellThumbnail(string filePath, int sizePx = 256) {
            if (!File.Exists(filePath)) return null;

            var iid = new Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b");
            int hr = SHCreateItemFromParsingName(filePath, IntPtr.Zero, ref iid, out IntPtr ppv);
            if (hr != 0 || ppv == IntPtr.Zero) return null;

            IntPtr hBitmap = IntPtr.Zero;
            try {
                var factory = (IShellItemImageFactory)Marshal.GetObjectForIUnknown(ppv);
                var requested = new SIZE { cx = sizePx, cy = sizePx };
                factory.GetImage(requested, SIIGBF.RESIZETOFIT, out hBitmap);

                if (hBitmap == IntPtr.Zero) return null;

                using var img = Image.FromHbitmap(hBitmap);
                // Make a managed copy so we can safely delete the native HBITMAP
                using var bmp = new Bitmap(img);
                using var ms = new MemoryStream();
                bmp.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
            finally {
                if (hBitmap != IntPtr.Zero) DeleteObject(hBitmap);
                if (ppv != IntPtr.Zero) Marshal.Release(ppv);
            }
        }
    }
}
