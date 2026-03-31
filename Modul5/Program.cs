using Modul5;
using System;
using System.Xml.Schema;

public class Program
{

    public static void Main()
    {
        int a= 1030;
        int b= 8240;
        int c = 0018;
        Penjumlahan penjumlahan = new Penjumlahan();
        penjumlahan.JumlahTigaAngka(a,b,c);

        SimpleDataBase<string> simpleDataBase = new SimpleDataBase<string>();
        simpleDataBase.AddNewData("Data Pertama");
        simpleDataBase.AddNewData("Data Kedua");
        simpleDataBase.PrintAllData();
    }
}