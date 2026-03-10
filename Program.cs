namespace Exercise_Ch12_3_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userInput;
            Console.Write("請輸入出價次數=>");
            userInput = Console.ReadLine() ?? "0";
            int times = Convert.ToInt32(userInput);
            try
            {
                Console.WriteLine("例外處理開始");
                // 丟出MyException例外
                if (times >= 10)
                    throw new MyException("出價次數太多!");
            }
            catch (MyException ex)
            {
                Console.WriteLine("程式錯誤: " + ex.ToString());
            }
            finally
            {
                Console.WriteLine("例外處理結束(複寫master):" + times);
            }
            Console.Read();

        }
    }
}
