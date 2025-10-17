namespace OS_Lab2
{
    public partial class Form1 : Form
    {
        // Основной поток для координации вычислений
        private Thread mainThread = null;
        // Дополнительные потоки для двух каталогов
        private Thread firstThread = null;
        private Thread secondThread = null;

        public Form1()
        {
            InitializeComponent(); // Инициализация элементов формы (лейблы, кнопки и т.д.)
        }

        // Нажатие кнопки "Проверить"
        private void button_Check_Click(object sender, EventArgs e)
        {
            string path1 = label1.Text; // путь первого каталога
            string path2 = label2.Text; // путь второго каталога

            // Проверка корректности: пути не пустые и не одинаковые
            if (string.IsNullOrEmpty(path1) || string.IsNullOrEmpty(path2) || path1 == path2)
                return;

            // Результат подсчета для первого каталога
            int firstCatalogResult = 0;
            firstThread = new Thread(() =>
            {
                FileService fs = new FileService();
                firstCatalogResult = fs.CountDirsWithoutHiddenFiles(path1); // вычисляем в отдельном потоке
            });

            // Результат подсчета для второго каталога
            int secondCatalogResult = 0;
            secondThread = new Thread(() =>
            {
                FileService fs = new FileService();
                secondCatalogResult = fs.CountDirsWithoutHiddenFiles(path2); // вычисляем в отдельном потоке
            });

            // Основной поток, который запускает оба потока и ждёт их завершения
            mainThread = new Thread(() =>
            {
                try
                {
                    firstThread.Start();   // запуск первого потока
                    secondThread.Start();  // запуск второго потока
                    firstThread.Join();    // ожидание завершения первого потока
                    secondThread.Join();   // ожидание завершения второго потока

                    // Сравнение результатов и вывод сообщения
                    if (firstCatalogResult > secondCatalogResult)
                    {
                        MessageBox.Show($"В первом каталоге больше папок без скрытых файлов: {firstCatalogResult} > {secondCatalogResult}",
                                        "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (firstCatalogResult < secondCatalogResult)
                    {
                        MessageBox.Show($"Во втором каталоге больше папок без скрытых файлов: {firstCatalogResult} < {secondCatalogResult}",
                                        "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Количество папок без скрытых файлов одинаково: {firstCatalogResult} = {secondCatalogResult}",
                                        "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    // Если что-то пошло не так, например Win32 ошибка при поиске файлов
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            });

            mainThread.Start(); // Запуск основного потока
        }

        // Нажатие на лейбл первого пути — открываем диалог выбора папки
        private void label_FirstPath_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog
            {
                ShowNewFolderButton = false,           // запрещаем создавать новые папки в диалоге
                Description = "Выберите первый каталог:" // подпись в диалоге
            };
            if (dialog.ShowDialog() == DialogResult.OK)
                label1.Text = dialog.SelectedPath; // сохраняем выбранный путь
        }

        // Нажатие на лейбл второго пути
        private void label_SecondPath_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog
            {
                ShowNewFolderButton = false,
                Description = "Выберите второй каталог:"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
                label2.Text = dialog.SelectedPath;
        }

        // Когда форма закрывается — ждём завершения потоков
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (mainThread != null && mainThread.IsAlive)
                mainThread.Join();
        }
    }
}
