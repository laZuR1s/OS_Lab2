using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices.ComTypes; // <-- для FILETIME


namespace OS_Lab2
{
    internal class FileService
    {
        // Основная функция — рекурсивно подсчитывает количество каталогов без скрытых файлов
        public int CountDirsWithoutHiddenFiles(string path)
        {
            int count = 0; // счетчик каталогов без скрытых файлов

            // структура для хранения информации о файле/каталоге
            WIN32_FIND_DATA data;
            IntPtr handle = FindFirstFile(Path.Combine(path, "*"), out data); // начинаем поиск

            if (handle == INVALID_HANDLE_VALUE) // если ошибка
                throw new Win32Exception(Marshal.GetLastWin32Error());

            try
            {
                do
                {
                    // проверяем, что это каталог и он не "." или ".."
                    if ((data.dwFileAttributes & FileAttributes.Directory) != 0
                        && data.cFileName != "." && data.cFileName != "..")
                    {
                        string subDir = Path.Combine(path, data.cFileName);

                        // если в каталоге нет скрытых файлов — увеличиваем счетчик
                        if (!ContainsHiddenFiles(subDir))
                            count++;

                        // рекурсивно обходим все вложенные папки
                        count += CountDirsWithoutHiddenFiles(subDir);
                    }
                } while (FindNextFile(handle, out data)); // ищем следующий файл/каталог
            }
            finally
            {
                FindClose(handle); // освобождаем дескриптор поиска
            }

            return count;
        }

        // Проверка, есть ли скрытые файлы в каталоге
        private bool ContainsHiddenFiles(string path)
        {
            WIN32_FIND_DATA data;
            IntPtr handle = FindFirstFile(Path.Combine(path, "*"), out data);
            if (handle == INVALID_HANDLE_VALUE)
                return false; // если каталог пуст или ошибка — считаем, что скрытых файлов нет

            try
            {
                do
                {
                    // если файл скрытый и не каталог
                    if ((data.dwFileAttributes & FileAttributes.Hidden) != 0
                        && (data.dwFileAttributes & FileAttributes.Directory) == 0)
                        return true; // найден скрытый файл
                } while (FindNextFile(handle, out data));
            }
            finally
            {
                FindClose(handle); // освобождаем ресурс
            }
            return false; // скрытых файлов нет
        }

        #region Win32 API
        private const int MAX_PATH = 260;

        // структура WIN32_FIND_DATA для работы с FindFirstFile/FindNextFile
        [Serializable]
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct WIN32_FIND_DATA
        {
            public FileAttributes dwFileAttributes; // атрибуты файла
            public FILETIME ftCreationTime;          // время создания
            public FILETIME ftLastAccessTime;       // время последнего доступа
            public FILETIME ftLastWriteTime;        // время последней модификации
            public int nFileSizeHigh;                // старшие биты размера
            public int nFileSizelow;                 // младшие биты размера
            public int dwReserved0;                  // зарезервировано
            public int dwReserved1;                  // зарезервировано
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_PATH)]
            public string cFileName;                 // имя файла/каталога
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)]
            public string cAlternate;                // альтернативное имя 8.3
        }

        [DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr FindFirstFile(string lpFileName, out WIN32_FIND_DATA lpFindFileData);

        [DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool FindNextFile(IntPtr hFindFile, out WIN32_FIND_DATA lpFindFileData);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FindClose(IntPtr hFindFile);

        private static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);
        #endregion
    }

}
