
using Microsoft.Win32;
using System.IO;

namespace LibMas
{
    public static class Class1
    {
        
        /// <summary>
        /// Сохранение массива в файл
        /// </summary>
        /// <param name="mas">Имя массива</param>
        public static void Save(int[] mas)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.DefaultExt = ".txt";
            save.Filter = "Все файлы (*.*) | *.*";
            save.Title = "Сохранение массива в файл";
            if (save.ShowDialog() == true)
            {
                StreamWriter strW = new StreamWriter(save.FileName);
                strW.WriteLine(mas.Length);
                for (int i = 0; i < mas.Length; i++)
                {
                    strW.WriteLine(mas[i]);
                }
                strW.Close();
            }
        }
        /// <summary>
        /// Чтение массива из файла
        /// </summary>
        /// <param name="mas">Имя массива</param>
        public static void Open(ref int [] mas)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.DefaultExt = ".txt";
            open.Filter = "Всe файлы (*.*) | *.*";
            open.Title = "Чтение массива из файла";
            if (open.ShowDialog() == true)
            {
                StreamReader strR = new StreamReader(open.FileName);
                int length = Convert.ToInt32(strR.ReadLine());
                mas = new int[length];
                for (int i = 0; i < mas.Length; i++)
                {
                    mas[i] = Convert.ToInt32(strR.ReadLine());
                }
                strR.Close();
            }
        }
    }

}
namespace LibMas_12 
{
    public static class CountClass
    {
        /// <summary>
        /// Генерация массива со случайными значениями
        /// </summary>
        /// <param name="mas">Имя массива</param>
        /// <param name="length">Размер массива</param>
        /// <param name="diapozon">Диапозон значений массива</param>
        public static void Fill(out int[] mas, int length, int diapozon)
        {
            Random rand = new Random();
            mas = new int[length];
            for (int i = 0; i < length; i++)
            {
                mas[i] = rand.Next(0, diapozon);
            }
        }
        /// <summary>
        /// Расчёт суммы элементов массива
        /// </summary>
        /// <param name="mas">Имя массива</param>
        /// <param name="sum">Сумаа его элементов</param>
        public static void Sum(int[] mas, out int sum)
        {
            sum = 0;
            for (int i = 0; i < mas.Length; i++)
            {
                if (mas[i] > 15) sum = sum + mas[i];
            }
        }
    }
}

