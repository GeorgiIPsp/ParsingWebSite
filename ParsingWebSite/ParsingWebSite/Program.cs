using CsvHelper;
using HtmlAgilityPack;
using System.Globalization;

// --- Методы

// Метод для загрузки сайта
static HtmlDocument GetDocument(string url)
{
    try
    {
        HtmlWeb web = new HtmlWeb();
        HtmlDocument doc = web.Load(url);
        return doc;
    }
    catch (Exception ex)
    {
        Console.WriteLine("Проверьте подключение к интернету или правильность ссылки на сайт!");
        throw new Exception("Проверьте подключение к интернету или правильность ссылки на сайт!");
    }
}

// Метод получения конкретных данных с сайта
static List<string> GetLinks(string url)
{
    int countPage = 0;

    List<string> paginList = new List<string>();
    var dataLinks = new List<string>();
    HtmlDocument panigationDocument = GetDocument(url);
    var paginationFind = panigationDocument.DocumentNode.SelectNodes("//ul[contains(@class, 'pagination')]//li/a");
    if (paginationFind != null && paginationFind.Count() > 0)
    {
        foreach (var pagin in paginationFind)
        {
            string textContent = pagin.InnerText;
            if (!string.IsNullOrEmpty(textContent))
            {

                paginList.Add(textContent);
                countPage = int.Parse(paginList.Max());
            }
        }
    }
    Console.WriteLine("Получение данных с сайта...");
    
    for (int i = 0; i < countPage; i++)
    {
        HtmlDocument doc = GetDocument(url + $"?c7928-page={i + 1}");
        var colth = doc.DocumentNode.SelectNodes(".//th");
        var col = doc.DocumentNode.SelectNodes(".//td");
        try
        {
            if (i + 1 == 1)
            {
                if (colth != null && colth.Count() > 0)
                {
                    foreach (var column in colth)
                    {
                        string textContent = column.InnerText;
                        if (!string.IsNullOrEmpty(textContent))
                        {

                            dataLinks.Add(textContent);
                        }
                    }
                }
            }
        

            if (col != null && col.Count() > 0)
            {
                foreach (var column in col)
                {
                    string textContent = column.InnerText;
                    if (!string.IsNullOrEmpty(textContent))
                    {

                        dataLinks.Add(textContent);
                    }
                }
            }
            Console.WriteLine($"Готово {i + 1} из {countPage}");
           
        }
        catch (Exception ex)
        {
            throw new Exception("Данные отсувствуют");
        }
    }
    Console.WriteLine("Успешное получение данных!");
    return dataLinks;


}

// Метод для преобразование в csv файл
static void ExportToCSV(List<string> data)
{
    int countColumn = 0;
    Console.WriteLine("Создание файла Bond.csv...");
    try
    {
        using (var writer = new StreamWriter("../../../Documents/Bond.csv"))
        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        {
            foreach (var Data in data)
            {

                csv.WriteField(Data);
                countColumn++;

                if (countColumn == 9)
                {
                    csv.NextRecord();
                    countColumn = 0;
                }
            }
        }
        Console.WriteLine("Файл успешно создан!");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
    }

}
// --- Методы






var dataTable = GetLinks("https://www.wienerborse.at/en/bonds/");
ExportToCSV(dataTable);
