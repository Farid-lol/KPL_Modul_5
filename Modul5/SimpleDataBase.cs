using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modul5
{
    public class SimpleDataBase<T>
    {
        List<T> storedData;
        List<DateTime> inputDates;

        public SimpleDataBase()
        {
            storedData = new List<T>();
            inputDates = new List<DateTime>();
        }
        public void AddNewData(T data)
        {
            storedData.Add(data);
            inputDates.Add(DateTime.Now);
        }
        public void PrintAllData()
        {
            int count = 0;
            foreach (T data in storedData)
            {
                count++;
                Console.WriteLine($"Data {count} berisi : {storedData[count - 1]} yang disimpan pada waktu {inputDates[count - 1]}");
            }
        }
    }
}
