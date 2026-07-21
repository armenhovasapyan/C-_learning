namespace src {
    interface IDataProvider {
        string GetData();
    }

    interface IDataProcessor {
        void ProcessData(IDataProvider provider);
    }

    class ConsoleDataProcessor : IDataProcessor {
        public void ProcessData(IDataProvider provider) {
            Console.WriteLine(provider.GetData());
        }
    }

    class DbDataProvider: IDataProvider {
        public string GetData() {
            return "Class: DbDataProvider, Method: GetData";
        }
    }

    class FileDataProvider: IDataProvider {
        public string GetData() {
            return "Class: FileDataProvider, Method: GetData";
        }
    }

    class ApiDataProvider: IDataProvider {
        public string GetData() {
            return "Class: ApiDataProvider, Method: GetData";
        }
    }
}