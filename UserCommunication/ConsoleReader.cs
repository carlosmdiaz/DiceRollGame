namespace DiceRollGame.UserCommunication
{
    public static class ConsoleReader
    {
        public static int ReadInteger(string messsage)
        {
            int result;
            do
            {
                System.Console.WriteLine(messsage);
            } while (!int.TryParse(Console.ReadLine(), out result));

            return result;

        }
    }
}