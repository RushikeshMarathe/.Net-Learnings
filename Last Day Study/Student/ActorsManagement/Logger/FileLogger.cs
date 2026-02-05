namespace ActorsManagement.Logger
{
    public class FileLogger
    {
        private static FileLogger _fileLogger = new FileLogger();

        private FileLogger() { }

        public static FileLogger CurrentLogger()
        {
            return _fileLogger;
        }


        public void Log(string message)
        {
            string path = "D:\\LoggerData\\Log.txt";

            FileStream fileStream = null;

            if(File.Exists(path))
            {
                fileStream = new FileStream(path,FileMode.Append,FileAccess.Write);
            }
            else
            {
                fileStream = new FileStream(path,FileMode.Open, FileAccess.Write);
            }


            StreamWriter writer = new StreamWriter(fileStream);

            writer.WriteLine("Logged at " + DateTime.Now.ToString() + message);

            writer.Close();
            fileStream.Close();

        }
        
    }
}
